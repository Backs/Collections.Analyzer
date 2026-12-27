using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Collections.Analyzer.Diagnostics;

internal static class AnalyzerConfigHelper
{
    private static readonly ConditionalWeakTable<SyntaxTree, ConcurrentDictionary<string, object>> ConfigCache = new();
    private static readonly char[] Separators = [','];

    public static T GetConfig<T>(AnalyzerOptions options, SyntaxTree syntaxTree, Func<AnalyzerConfigOptions, T> factory)
    {
        return GetConfig(options, syntaxTree, typeof(T).FullName ?? typeof(T).Name, factory);
    }

    public static T GetConfig<T>(AnalyzerOptions options, SyntaxTree syntaxTree, string configKey, Func<AnalyzerConfigOptions, T> factory)
    {
        var typeConfigs = ConfigCache.GetValue(syntaxTree, _ => new ConcurrentDictionary<string, object>());
        return (T)typeConfigs.GetOrAdd(configKey, _ => factory(options.AnalyzerConfigOptionsProvider.GetOptions(syntaxTree))!);
    }

    public static string[] GetList(AnalyzerConfigOptions options, string optionName, string[] defaultValues)
    {
        if (!options.TryGetValue(optionName, out var value) || string.IsNullOrWhiteSpace(value)) return defaultValues;
        var list = value.Split(Separators, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .ToArray();
        return list.Length > 0 ? list : defaultValues;

    }
}
