using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Collections.Analyzer.Diagnostics;

internal static class DataAccessHelper
{
    public static bool HasDataAccessMethodPrefix(string methodName, IReadOnlyCollection<string> prefixes)
    {
        return prefixes.Any(methodName.StartsWith);
    }

    public static bool HasBulkMethodSubstring(string methodName, IReadOnlyCollection<string> bulkSubstrings)
    {
        return bulkSubstrings.Any(methodName.Contains);
    }

    public static bool IsDataAccessMethod(IMethodSymbol methodSymbol, DataAccessConfig config)
    {
        if (methodSymbol.IsStatic)
        {
            return false;
        }

        var methodName = methodSymbol.Name;

        if (!HasDataAccessMethodPrefix(methodName, config.DataAccessMethodPrefixes))
        {
            return false;
        }

        if (HasBulkMethodSubstring(methodName, config.BulkMethodSubstrings))
        {
            return false;
        }

        if (methodSymbol.Parameters.Any(p => IsBulkParameter(p.Type)))
        {
            return false;
        }

        return IsDataAccessType(methodSymbol.ContainingType, config);
    }

    private static bool IsBulkParameter(ITypeSymbol? typeSymbol)
    {
        if (typeSymbol == null)
        {
            return false;
        }

        if (typeSymbol.SpecialType == SpecialType.System_String)
        {
            return false;
        }

        if (typeSymbol is IArrayTypeSymbol arrayType)
        {
            // Allow byte[] as a non-bulk parameter (often used for blobs, keys, etc.)
            return arrayType.ElementType.SpecialType != SpecialType.System_Byte;
        }

        // Check for generic collections (IEnumerable<T>, List<T>, etc.)
        if (typeSymbol.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T)
        {
            return true;
        }

        return typeSymbol.AllInterfaces.Any(i =>
            i.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T);
    }

    private static bool IsDataAccessType(INamedTypeSymbol? type, DataAccessConfig config)
    {
        if (type == null)
        {
            return false;
        }

        for (var current = type; current != null; current = current.BaseType)
        {
            if (IsDataAccessTypeName(current.Name, config.DataAccessTypeSubstrings))
            {
                return true;
            }
        }

        return type.AllInterfaces.Any(t => IsDataAccessTypeName(t.Name, config.DataAccessTypeSubstrings));
    }

    private static bool IsDataAccessTypeName(string? typeName, IReadOnlyCollection<string> substrings)
    {
        return !string.IsNullOrEmpty(typeName) && substrings.Any(sub => typeName!.Contains(sub));
    }
}
