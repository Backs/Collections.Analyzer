using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Collections.Analyzer.Diagnostics.CI0012;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EntityNullCheckAnalyzer : DiagnosticAnalyzer
{
    private const string DiagnosticId = "CI0012";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Rule);

    internal static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        Resources.CI0012_Title,
        Resources.CI0012_MessageFormat,
        Categories.Performance,
        DiagnosticSeverity.Warning,
        true,
        Resources.CI0012_Description,
        helpLinkUri: "https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0012.md"
    );

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeInvocation, SyntaxKind.InvocationExpression);
    }

    private static void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not InvocationExpressionSyntax invocation) return;

        SimpleNameSyntax? nameSyntax = invocation.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name,
            SimpleNameSyntax simpleName => simpleName,
            _ => null
        };

        if (nameSyntax == null) return;

        var methodName = nameSyntax.Identifier.ValueText;
        if (string.IsNullOrEmpty(methodName)) return;

        var config = DataAccessConfig.GetConfig(context, DiagnosticId);
        if (!DataAccessHelper.HasDataAccessMethodPrefix(methodName, config.DataAccessMethodPrefixes) ||
            DataAccessHelper.HasBulkMethodSubstring(methodName, config.BulkMethodSubstrings))
        {
            return;
        }

        var symbolInfo = context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken);
        if (symbolInfo.Symbol is not IMethodSymbol methodSymbol) return;

        if (!DataAccessHelper.IsDataAccessMethod(methodSymbol, config)) return;
        if (!CanReturnTypeBeNull(methodSymbol)) return;

        // Skip analysis if inside a test method, and it's not explicitly enabled via .editorconfig
        if (!config.AnalyzeTestMethodsEnabled && TestMethodHelper.IsInsideTestMethod(context.SemanticModel, invocation.SpanStart, context.CancellationToken))
        {
            return;
        }

        if (IsInvocationUsedOnlyForNullCheck(invocation, context))
        {
            var diagnostic = Diagnostic.Create(Rule, invocation.GetLocation(), methodSymbol.Name);
            context.ReportDiagnostic(diagnostic);
        }
    }

    private static bool IsInvocationUsedOnlyForNullCheck(
        InvocationExpressionSyntax invocation,
        SyntaxNodeAnalysisContext context)
    {
        var current = (ExpressionSyntax)invocation;
        while (current.Parent is ParenthesizedExpressionSyntax or AwaitExpressionSyntax)
        {
            current = (ExpressionSyntax)current.Parent;
        }

        var parent = current.Parent;
        if (parent == null) return false;

        // Pattern 1: Direct comparison to null / default
        if (parent is BinaryExpressionSyntax binary && IsNullCheckBinary(binary, current))
        {
            return true;
        }

        // Pattern 2: Direct pattern matching against null / empty pattern / object
        if (parent is IsPatternExpressionSyntax isPattern && isPattern.Expression == current && IsNullPattern(isPattern.Pattern))
        {
            return true;
        }

        // Pattern 3: Direct argument to object.ReferenceEquals(target, null) or Equals(target, null)
        if (parent is ArgumentSyntax arg &&
            arg.Parent is ArgumentListSyntax argList &&
            argList.Parent is InvocationExpressionSyntax methodInvocation &&
            IsNullCheckMethodInvocation(methodInvocation, context.SemanticModel, current, context.CancellationToken))
        {
            return true;
        }

        // Pattern 4: Initializer of a local variable where ALL usages of that variable are null checks
        if (parent is EqualsValueClauseSyntax equalsValueClause &&
            equalsValueClause.Parent is VariableDeclaratorSyntax variableDeclarator &&
            equalsValueClause.Value == current)
        {
            var localSymbol = context.SemanticModel.GetDeclaredSymbol(variableDeclarator, context.CancellationToken) as ILocalSymbol;
            if (localSymbol != null)
            {
                var scopeNode = variableDeclarator.Ancestors().FirstOrDefault(n =>
                    n is MethodDeclarationSyntax
                      or LocalFunctionStatementSyntax
                      or AnonymousFunctionExpressionSyntax
                      or AccessorDeclarationSyntax
                      or ConstructorDeclarationSyntax
                      or DestructorDeclarationSyntax
                      or OperatorDeclarationSyntax
                      or ConversionOperatorDeclarationSyntax
                      or PropertyDeclarationSyntax
                      or IndexerDeclarationSyntax
                      or BlockSyntax)
                    ?? variableDeclarator.SyntaxTree.GetRoot(context.CancellationToken);

                var localName = localSymbol.Name;
                var hasUsages = false;

                foreach (var id in scopeNode.DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (id.Identifier.ValueText != localName) continue;

                    var symbol = context.SemanticModel.GetSymbolInfo(id, context.CancellationToken).Symbol;
                    if (!SymbolEqualityComparer.Default.Equals(symbol, localSymbol)) continue;

                    hasUsages = true;
                    if (!IsUsageInNullCheck(id, context.SemanticModel, context.CancellationToken))
                    {
                        return false;
                    }
                }

                if (hasUsages)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsUsageInNullCheck(
        IdentifierNameSyntax usage,
        SemanticModel semanticModel,
        CancellationToken cancellationToken)
    {
        var current = (ExpressionSyntax)usage;
        while (current.Parent is ParenthesizedExpressionSyntax)
        {
            current = (ExpressionSyntax)current.Parent;
        }

        var parent = current.Parent;
        if (parent is BinaryExpressionSyntax binary)
        {
            return IsNullCheckBinary(binary, current);
        }

        if (parent is IsPatternExpressionSyntax isPattern && isPattern.Expression == current)
        {
            return IsNullPattern(isPattern.Pattern);
        }

        if (parent is ArgumentSyntax arg &&
            arg.Parent is ArgumentListSyntax argList &&
            argList.Parent is InvocationExpressionSyntax methodInvocation)
        {
            return IsNullCheckMethodInvocation(methodInvocation, semanticModel, current, cancellationToken);
        }

        return false;
    }

    private static bool IsNullCheckBinary(BinaryExpressionSyntax binary, ExpressionSyntax target)
    {
        if (binary.IsKind(SyntaxKind.IsExpression))
        {
            var left = Unwrap(binary.Left);
            var targetUnwrapped = Unwrap(target);
            if (AreEquivalent(left, targetUnwrapped) &&
                binary.Right is PredefinedTypeSyntax predefined &&
                predefined.Keyword.IsKind(SyntaxKind.ObjectKeyword))
            {
                return true;
            }
            return false;
        }

        if (!binary.IsKind(SyntaxKind.EqualsExpression) && !binary.IsKind(SyntaxKind.NotEqualsExpression))
        {
            return false;
        }

        var leftSide = Unwrap(binary.Left);
        var rightSide = Unwrap(binary.Right);
        var targetNode = Unwrap(target);

        if (IsNullLiteral(leftSide) && AreEquivalent(rightSide, targetNode))
        {
            return true;
        }

        if (IsNullLiteral(rightSide) && AreEquivalent(leftSide, targetNode))
        {
            return true;
        }

        return false;
    }

    private static bool IsNullLiteral(ExpressionSyntax? expr)
    {
        if (expr == null) return false;
        expr = Unwrap(expr);
        return expr.IsKind(SyntaxKind.NullLiteralExpression) ||
               expr.IsKind(SyntaxKind.DefaultLiteralExpression) ||
               expr is DefaultExpressionSyntax;
    }

    private static ExpressionSyntax Unwrap(ExpressionSyntax expression)
    {
        while (true)
        {
            if (expression is ParenthesizedExpressionSyntax p)
            {
                expression = p.Expression;
            }
            else if (expression is AwaitExpressionSyntax a)
            {
                expression = a.Expression;
            }
            else
            {
                break;
            }
        }
        return expression;
    }

    private static bool AreEquivalent(ExpressionSyntax? a, ExpressionSyntax? b)
    {
        if (a == null || b == null) return false;
        a = Unwrap(a);
        b = Unwrap(b);
        return a == b || a.Span == b.Span;
    }

    private static bool IsNullPattern(PatternSyntax? pattern)
    {
        if (pattern == null) return false;

        while (pattern is ParenthesizedPatternSyntax p)
        {
            pattern = p.Pattern;
        }

        if (pattern is ConstantPatternSyntax constantPattern)
        {
            return IsNullLiteral(constantPattern.Expression);
        }

        if (pattern is UnaryPatternSyntax unaryPattern && unaryPattern.IsKind(SyntaxKind.NotPattern))
        {
            return IsNullPattern(unaryPattern.Pattern);
        }

        if (pattern is RecursivePatternSyntax recursivePattern)
        {
            return recursivePattern.PropertyPatternClause != null &&
                   recursivePattern.PropertyPatternClause.Subpatterns.Count == 0 &&
                   recursivePattern.PositionalPatternClause == null &&
                   recursivePattern.Designation == null;
        }

        if (pattern is TypePatternSyntax typePattern)
        {
            return typePattern.Type is PredefinedTypeSyntax predefined &&
                   predefined.Keyword.IsKind(SyntaxKind.ObjectKeyword);
        }

        if (pattern is DeclarationPatternSyntax declarationPattern)
        {
            return declarationPattern.Type is PredefinedTypeSyntax predefined &&
                   predefined.Keyword.IsKind(SyntaxKind.ObjectKeyword) &&
                   (declarationPattern.Designation == null || declarationPattern.Designation is DiscardDesignationSyntax);
        }

        return false;
    }

    private static bool IsNullCheckMethodInvocation(
        InvocationExpressionSyntax invocationExpr,
        SemanticModel semanticModel,
        ExpressionSyntax target,
        CancellationToken cancellationToken)
    {
        if (invocationExpr.ArgumentList.Arguments.Count != 2)
        {
            return false;
        }

        var arg0 = Unwrap(invocationExpr.ArgumentList.Arguments[0].Expression);
        var arg1 = Unwrap(invocationExpr.ArgumentList.Arguments[1].Expression);
        var targetUnwrapped = Unwrap(target);

        var isArg0Null = IsNullLiteral(arg0);
        var isArg1Null = IsNullLiteral(arg1);

        if (!isArg0Null && !isArg1Null)
        {
            return false;
        }

        if (isArg0Null && !AreEquivalent(arg1, targetUnwrapped))
        {
            return false;
        }

        if (isArg1Null && !AreEquivalent(arg0, targetUnwrapped))
        {
            return false;
        }

        SimpleNameSyntax? nameSyntax = invocationExpr.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name,
            SimpleNameSyntax simpleName => simpleName,
            _ => null
        };

        if (nameSyntax == null)
        {
            return false;
        }

        var methodName = nameSyntax.Identifier.ValueText;
        if (methodName != nameof(object.ReferenceEquals) && methodName != nameof(object.Equals))
        {
            return false;
        }

        var symbol = semanticModel.GetSymbolInfo(invocationExpr, cancellationToken).Symbol as IMethodSymbol;
        if (symbol == null)
        {
            return false;
        }

        if (symbol.ContainingType?.SpecialType != SpecialType.System_Object)
        {
            return false;
        }

        return symbol.Name == nameof(object.ReferenceEquals) || symbol.Name == nameof(object.Equals);
    }

    private static bool CanReturnTypeBeNull(IMethodSymbol methodSymbol)
    {
        if (methodSymbol.ReturnsVoid)
        {
            return false;
        }

        var returnType = methodSymbol.ReturnType;
        if (returnType == null)
        {
            return false;
        }

        if (returnType is INamedTypeSymbol namedType &&
            (namedType.Name == "Task" || namedType.Name == "ValueTask"))
        {
            if (namedType.TypeArguments.Length == 0)
            {
                return false;
            }

            returnType = namedType.TypeArguments[0];
        }

        if (returnType == null)
        {
            return false;
        }

        if (returnType.IsValueType && returnType.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T)
        {
            return false;
        }

        return true;
    }
}
