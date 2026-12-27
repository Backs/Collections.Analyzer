using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Collections.Analyzer.Diagnostics.CI0008;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class ArrayContainsToHashSetDiagnostic : DiagnosticAnalyzer
{
    private const string MinArrayLengthOption = "dotnet_diagnostic.CI0008.min_items_count";
    private const int DefaultMinArrayLength = 1;

    internal static readonly DiagnosticDescriptor Rule = new(
        "CI0008",
        Resources.CI0008_Title,
        Resources.CI0008_MessageFormat,
        Categories.Performance,
        DiagnosticSeverity.Info,
        true,
        Resources.CI0008_Description,
        helpLinkUri: "https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0008.md"
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSyntaxNodeAction(AnalyzeLocalDeclaration, SyntaxKind.LocalDeclarationStatement);
        context.RegisterSyntaxNodeAction(AnalyzeFieldDeclaration, SyntaxKind.FieldDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzePropertyDeclaration, SyntaxKind.PropertyDeclaration);
    }

    private static void AnalyzeLocalDeclaration(SyntaxNodeAnalysisContext context)
    {
        var minLength = GetMinArrayLength(context);
        var localDeclaration = (LocalDeclarationStatementSyntax)context.Node;

        foreach (var variable in localDeclaration.Declaration.Variables)
        {
            AnalyzeVariable(context, variable, localDeclaration.Declaration.Type, minLength);
        }
    }

    private static void AnalyzeFieldDeclaration(SyntaxNodeAnalysisContext context)
    {
        var minLength = GetMinArrayLength(context);
        var fieldDeclaration = (FieldDeclarationSyntax)context.Node;

        foreach (var variable in fieldDeclaration.Declaration.Variables)
        {
            AnalyzeVariable(context, variable, fieldDeclaration.Declaration.Type, minLength);
        }
    }

    private static void AnalyzePropertyDeclaration(SyntaxNodeAnalysisContext context)
    {
        var minLength = GetMinArrayLength(context);
        var propertyDeclaration = (PropertyDeclarationSyntax)context.Node;

        var typeInfo = context.SemanticModel.GetTypeInfo(propertyDeclaration.Type, context.CancellationToken);
        if (typeInfo.Type is not IArrayTypeSymbol arrayType)
            return;

        var initializer = propertyDeclaration.Initializer;
        if (initializer == null)
            return;

        var arrayInitializer = FindArrayInitializer(initializer);
        if (arrayInitializer == null)
            return;

        var arraySize = CountArrayElements(arrayInitializer);

        if (arraySize < minLength)
            return;

        var propertySymbol = context.SemanticModel.GetDeclaredSymbol(propertyDeclaration, context.CancellationToken);
        if (propertySymbol == null)
            return;

        var typeDeclaration = propertyDeclaration.FirstAncestorOrSelf<TypeDeclarationSyntax>();
        if (typeDeclaration == null)
            return;

        var usageAnalysis = AnalyzeVariableUsage(typeDeclaration, propertySymbol, context);

        if (usageAnalysis.ShouldWarn)
        {
            var diagnostic = Diagnostic.Create(
                Rule,
                propertyDeclaration.Identifier.GetLocation(),
                propertySymbol.Name,
                arrayType.ElementType.ToDisplayString()
            );
            context.ReportDiagnostic(diagnostic);
        }
    }

    private static bool IsContainsMethod(IMethodSymbol? methodSymbol, Compilation compilation)
    {
        if (methodSymbol == null || methodSymbol.Name != nameof(Enumerable.Contains))
            return false;

        var enumerableType = compilation.GetTypeByMetadataName("System.Linq.Enumerable");
        var memoryExtensionsType = compilation.GetTypeByMetadataName("System.MemoryExtensions");

        return SymbolEqualityComparer.Default.Equals(methodSymbol.ContainingType, enumerableType) ||
               (memoryExtensionsType != null && SymbolEqualityComparer.Default.Equals(methodSymbol.ContainingType, memoryExtensionsType));
    }

    private static SyntaxNode? FindArrayInitializer(EqualsValueClauseSyntax? equalsValue)
    {
        return ExpressionExtensions.FindCollectionInitializer(equalsValue);
    }

    private static int CountArrayElements(SyntaxNode initializer)
    {
        return ExpressionExtensions.GetCollectionElementCount(initializer);
    }

    private static void AnalyzeVariable(SyntaxNodeAnalysisContext context,
        VariableDeclaratorSyntax variable,
        TypeSyntax typeSyntax, int minLength)
    {
        var typeInfo = context.SemanticModel.GetTypeInfo(typeSyntax, context.CancellationToken);
        var type = typeInfo.Type;
        if (type == null || type.TypeKind == TypeKind.Error)
        {
            var symbol = context.SemanticModel.GetDeclaredSymbol(variable, context.CancellationToken);
            type = symbol switch
            {
                ILocalSymbol localSymbol => localSymbol.Type,
                IFieldSymbol fieldSymbol => fieldSymbol.Type,
                _ => type
            };
        }

        if (type is not IArrayTypeSymbol arrayType)
            return;

        var initializer = FindArrayInitializer(variable.Initializer);
        if (initializer == null)
            return;

        var arraySize = CountArrayElements(initializer);
        if (arraySize < minLength)
            return;

        var variableSymbol = context.SemanticModel.GetDeclaredSymbol(variable, context.CancellationToken);
        if (variableSymbol == null)
            return;

        var scope = GetAnalysisScope(variable);
        if (scope == null)
            return;

        var usageAnalysis = AnalyzeVariableUsage(scope, variableSymbol, context);

        if (usageAnalysis.ShouldWarn)
        {
            var diagnostic = Diagnostic.Create(
                Rule,
                variable.Identifier.GetLocation(),
                variableSymbol.Name,
                arrayType.ElementType.ToDisplayString()
            );
            context.ReportDiagnostic(diagnostic);
        }
    }

    private static SyntaxNode? GetAnalysisScope(SyntaxNode node)
    {
        // For local variables - method, local function, accessor, or lambda
        var localScope = node.Ancestors().FirstOrDefault(a => a is BaseMethodDeclarationSyntax
            or LocalFunctionStatementSyntax
            or AccessorDeclarationSyntax
            or AnonymousFunctionExpressionSyntax);
        if (localScope != null)
            return localScope;

        // For fields - the entire containing type (class, struct, record)
        var typeDeclaration = node.FirstAncestorOrSelf<TypeDeclarationSyntax>();
        if (typeDeclaration != null)
            return typeDeclaration;

        return null;
    }

    private static UsageAnalysis AnalyzeVariableUsage(
        SyntaxNode scope,
        ISymbol variableSymbol,
        SyntaxNodeAnalysisContext context)
    {
        var result = new UsageAnalysis();
        var descendantNodes = scope.DescendantNodes();

        foreach (var node in descendantNodes)
        {
            if (node is not IdentifierNameSyntax identifier)
                continue;

            if (identifier.Identifier.ValueText != variableSymbol.Name)
                continue;

            var symbolInfo = context.SemanticModel.GetSymbolInfo(identifier, context.CancellationToken);
            var symbol = symbolInfo.Symbol ?? symbolInfo.CandidateSymbols.FirstOrDefault();
            if (!SymbolEqualityComparer.Default.Equals(symbol, variableSymbol))
                continue;

            if (IsContainsUsage(identifier, context))
            {
                result.HasContainsCall = true;
            }
            else
            {
                result.HasUnsupportedUsage = true;
            }
        }

        return result;
    }

    private static bool IsContainsUsage(IdentifierNameSyntax identifier, SyntaxNodeAnalysisContext context)
    {
        var current = (ExpressionSyntax)identifier;
        if (current.Parent is MemberAccessExpressionSyntax memberAccess && memberAccess.Name == identifier)
        {
            // E.g., this.arr or ClassName.arr
            current = memberAccess;
        }

        // Case: current.Contains(...)
        if (current.Parent is MemberAccessExpressionSyntax methodAccess &&
            methodAccess.Expression == current &&
            methodAccess.Parent is InvocationExpressionSyntax invocation)
        {
            var methodSymbol = context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol as IMethodSymbol;
            return IsContainsMethod(methodSymbol, context.Compilation);
        }

        // Case: current?.Contains(...)
        if (current.Parent is ConditionalAccessExpressionSyntax conditionalAccess &&
            conditionalAccess.Expression == current &&
            conditionalAccess.WhenNotNull is InvocationExpressionSyntax conditionalInvocation)
        {
            var methodSymbol = context.SemanticModel.GetSymbolInfo(conditionalInvocation, context.CancellationToken).Symbol as IMethodSymbol;
            return IsContainsMethod(methodSymbol, context.Compilation);
        }

        // Case: Enumerable.Contains(current, ...) or MemoryExtensions.Contains(current, ...)
        if (current.Parent is ArgumentSyntax argument &&
            argument.Expression == current &&
            argument.Parent is ArgumentListSyntax argumentList &&
            argumentList.Parent is InvocationExpressionSyntax staticInvocation)
        {
            if (argumentList.Arguments.IndexOf(argument) == 0)
            {
                var methodSymbol = context.SemanticModel.GetSymbolInfo(staticInvocation, context.CancellationToken).Symbol as IMethodSymbol;
                return IsContainsMethod(methodSymbol, context.Compilation) && methodSymbol?.IsStatic == true;
            }
        }

        return false;
    }

    private class UsageAnalysis
    {
        public bool HasContainsCall { get; set; }
        public bool HasUnsupportedUsage { get; set; }
        public bool ShouldWarn => HasContainsCall && !HasUnsupportedUsage;
    }
    private static int GetMinArrayLength(SyntaxNodeAnalysisContext context)
    {
        return AnalyzerConfigHelper.GetConfig(context.Options, context.Node.SyntaxTree, options =>
        {
            if (options.TryGetValue(MinArrayLengthOption, out var valueString) &&
                int.TryParse(valueString, out var value) && value >= 0)
            {
                return value;
            }

            return DefaultMinArrayLength;
        });
    }
}