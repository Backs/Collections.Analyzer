using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace Collections.Analyzer.Diagnostics;

internal static class TestMethodHelper
{
    private static readonly FrozenSet<string> TestAttributeNames =
        FrozenSet.ToFrozenSet<string>(
        [
            "FactAttribute", "TheoryAttribute", "TestAttribute", "TestCaseAttribute", "TestFixtureAttribute",
            "TestMethodAttribute", "TestClassAttribute"
        ]);

    private static bool IsTestMethod(IMethodSymbol methodSymbol)
    {
        if (HasTestAttribute(methodSymbol.GetAttributes())) return true;

        return methodSymbol.ContainingType != null &&
               HasTestAttribute(methodSymbol.ContainingType.GetAttributes());
    }

    public static bool IsInsideTestMethod(SemanticModel semanticModel, int position, CancellationToken cancellationToken = default)
    {
        for (var symbol = semanticModel.GetEnclosingSymbol(position, cancellationToken);
             symbol != null && symbol is not INamespaceSymbol;
             symbol = symbol.ContainingSymbol)
        {
            switch (symbol)
            {
                case IMethodSymbol method when IsTestMethod(method):
                case INamedTypeSymbol type when HasTestAttribute(type.GetAttributes()):
                    return true;
            }
        }

        return false;
    }

    private static bool HasTestAttribute(ImmutableArray<AttributeData> attributes)
    {
        return attributes.Any(attribute =>
        {
            var name = attribute.AttributeClass?.Name;
            return name != null && TestAttributeNames.Contains(name);
        });
    }
}
