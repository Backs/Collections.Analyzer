using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Collections.Analyzer.Diagnostics.CI0011;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NPlusOneQueryAnalyzer : DiagnosticAnalyzer
{
    private const string DiagnosticId = "CI0011";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Rule);

    internal static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        Resources.CI0011_Title,
        Resources.CI0011_MessageFormat,
        Categories.Performance,
        DiagnosticSeverity.Warning,
        true,
        Resources.CI0011_Description,
        helpLinkUri: "https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0011.md"
    );
    
    private static readonly HashSet<string> LinqMethodNames =
    [
        nameof(Enumerable.Select),
        nameof(Enumerable.Where),
        nameof(Enumerable.Any),
        nameof(Enumerable.All),
        nameof(Enumerable.Count),
        nameof(Enumerable.First),
        nameof(Enumerable.FirstOrDefault),
        nameof(Enumerable.Single),
        nameof(Enumerable.SingleOrDefault)
    ];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeLoopNode,
            SyntaxKind.ForEachStatement,
            SyntaxKind.ForStatement,
            SyntaxKind.ForEachVariableStatement);
        context.RegisterSyntaxNodeAction(AnalyzeLinqInvocation, SyntaxKind.InvocationExpression);
    }

    private static void AnalyzeLinqInvocation(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not InvocationExpressionSyntax invocation) return;

        if (invocation.Expression is not MemberAccessExpressionSyntax memberAccess) return;

        // Check if the method is one of the LINQ methods that can cause N+1 query issues when used with lambdas
        var methodName = memberAccess.Name.Identifier.ValueText;
        if (!LinqMethodNames.Contains(methodName)) return;

        if (invocation.ArgumentList.Arguments.Count == 0) return;
        var argument = invocation.ArgumentList.Arguments[0];

        // We are looking for lambda expressions passed to LINQ methods
        if (argument.Expression is not LambdaExpressionSyntax lambda) return;

        var body = lambda switch
        {
            SimpleLambdaExpressionSyntax simple => simple.Body,
            ParenthesizedLambdaExpressionSyntax parenthesized => parenthesized.Body,
            _ => null
        };

        if (body == null) return;

        var config = DataAccessConfig.GetConfig(context, DiagnosticId);
        
        // Skip analysis if we are inside a test method, and it's not explicitly enabled via .editorconfig
        if (!config.AnalyzeTestMethodsEnabled && TestMethodHelper.IsInsideTestMethod(context.SemanticModel, invocation.SpanStart, context.CancellationToken))
        {
            return;
        }

        var lambdaParameters = GetLambdaParameters(lambda, context.SemanticModel, context.CancellationToken);
        if (lambdaParameters.Count == 0) return;

        var innerInvocations = body.DescendantNodesAndSelf().OfType<InvocationExpressionSyntax>();
        foreach (var innerInvocation in innerInvocations)
        {
            AnalyzeInvocation(context, innerInvocation, lambdaParameters, config);
        }
    }

    private static ISet<ISymbol> GetLambdaParameters(LambdaExpressionSyntax lambda, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (semanticModel.GetSymbolInfo(lambda, cancellationToken).Symbol is IMethodSymbol lambdaMethodSymbol)
        {
            return lambdaMethodSymbol.Parameters.OfType<ISymbol>().ToImmutableHashSet(SymbolEqualityComparer.Default);
        }

        if (semanticModel.GetDeclaredSymbol(lambda, cancellationToken) is IMethodSymbol declaredLambdaMethod)
        {
            return declaredLambdaMethod.Parameters.OfType<ISymbol>().ToImmutableHashSet(SymbolEqualityComparer.Default);
        }

        IEnumerable<ParameterSyntax> parameters = lambda switch
        {
            SimpleLambdaExpressionSyntax simple => [simple.Parameter],
            ParenthesizedLambdaExpressionSyntax parenthesized => parenthesized.ParameterList.Parameters,
            _ => []
        };

        return parameters
            .Select(p => semanticModel.GetDeclaredSymbol(p, cancellationToken))
            .OfType<ISymbol>()
            .ToImmutableHashSet(SymbolEqualityComparer.Default);
    }

    private static void AnalyzeLoopNode(SyntaxNodeAnalysisContext context)
    {
        var loopNode = context.Node;

        var config = DataAccessConfig.GetConfig(context, DiagnosticId);
        // Skip analysis if we are inside a test method, and it's not explicitly enabled via .editorconfig
        if (!config.AnalyzeTestMethodsEnabled && TestMethodHelper.IsInsideTestMethod(context.SemanticModel, loopNode.SpanStart, context.CancellationToken))
        {
            return;
        }

        // Get variables declared by the loop (e.g., 'item' in 'foreach (var item in items)')
        var loopVariables = GetLoopVariableSymbols(loopNode, context.SemanticModel, context.CancellationToken);
        if (loopVariables.Count == 0)
        {
            return;
        }

        // Search for all method calls within the loop body
        var invocations = loopNode.DescendantNodes().OfType<InvocationExpressionSyntax>();
        foreach (var invocation in invocations)
        {
            AnalyzeInvocation(context, invocation, loopVariables, config);
        }
    }

    private static void AnalyzeInvocation(
        SyntaxNodeAnalysisContext context, 
        InvocationExpressionSyntax invocation, 
        ISet<ISymbol> loopVariables,
        DataAccessConfig config)
    {
        var nameSyntax = invocation.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name,
            SimpleNameSyntax simpleName => simpleName,
            _ => null
        };

        if (nameSyntax == null) return;

        var methodName = nameSyntax.Identifier.ValueText;
        if (!DataAccessHelper.HasDataAccessMethodPrefix(methodName, config.DataAccessMethodPrefixes) ||
            DataAccessHelper.HasBulkMethodSubstring(methodName, config.BulkMethodSubstrings))
        {
            return;
        }

        var methodSymbol = context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol as IMethodSymbol;
        if (methodSymbol == null)
        {
            return;
        }

        // Check if data access method first before running data flow analysis
        if (!DataAccessHelper.IsDataAccessMethod(methodSymbol, config))
        {
            return;
        }

        // Check if the invocation uses any of the loop variables
        if (!UsesLoopVariable(context, invocation, loopVariables))
        {
            return;
        }

        var diagnostic = Diagnostic.Create(Rule, invocation.GetLocation(), methodSymbol.Name);
        context.ReportDiagnostic(diagnostic);
    }

    private static bool UsesLoopVariable(
        SyntaxNodeAnalysisContext context, 
        InvocationExpressionSyntax invocation, 
        ISet<ISymbol> loopVariables)
    {
        foreach (var argument in invocation.ArgumentList.Arguments)
        {
            var dataFlowAnalysis = context.SemanticModel.AnalyzeDataFlow(argument.Expression);
            if (dataFlowAnalysis is { Succeeded: true } && dataFlowAnalysis.ReadInside.Any(loopVariables.Contains))
            {
                return true;
            }
        }

        return false;
    }

    private static ISet<ISymbol> GetLoopVariableSymbols(SyntaxNode loopNode, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        var symbols = new HashSet<ISymbol>(SymbolEqualityComparer.Default);

        switch (loopNode)
        {
            case ForEachStatementSyntax forEachStatement:
                var symbol = semanticModel.GetDeclaredSymbol(forEachStatement, cancellationToken);
                if (symbol != null) symbols.Add(symbol);
                break;

            case ForStatementSyntax forStatement:
                var variableDeclarator = forStatement.Declaration?.Variables.FirstOrDefault();
                if (variableDeclarator != null)
                {
                    var variableSymbol = semanticModel.GetDeclaredSymbol(variableDeclarator, cancellationToken);
                    if (variableSymbol != null) symbols.Add(variableSymbol);
                }
                break;

            case ForEachVariableStatementSyntax forEachVariableStatement:
                if (forEachVariableStatement.Variable is DeclarationExpressionSyntax declarationExpression)
                {
                    var designations = declarationExpression.Designation
                        .DescendantNodesAndSelf()
                        .OfType<SingleVariableDesignationSyntax>();

                    foreach (var designation in designations)
                    {
                        var declaredSymbol = semanticModel.GetDeclaredSymbol(designation, cancellationToken);
                        if (declaredSymbol != null) symbols.Add(declaredSymbol);
                    }
                }
                break;
        }

        return symbols;
    }
}
