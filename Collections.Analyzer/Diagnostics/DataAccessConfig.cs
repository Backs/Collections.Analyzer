using System.Collections.Generic;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Collections.Analyzer.Diagnostics;

internal sealed class DataAccessConfig
{
    public bool AnalyzeTestMethodsEnabled { get; }
    public IReadOnlyCollection<string> DataAccessTypeSubstrings { get; }
    public IReadOnlyCollection<string> DataAccessMethodPrefixes { get; }
    public IReadOnlyCollection<string> BulkMethodSubstrings { get; }

    private static readonly string[] DataAccessTypeSubstringsDefaults = ["Repository", "Reader", "Writer", "Handler"];
    private static readonly string[] DataAccessMethodPrefixesDefaults = ["Read", "Find", "Get", "TryRead", "TryGet", "TryFind"];
    private static readonly string[] BulkMethodSubstringsDefaults = ["Batch", "Bulk", "Range"];

    private DataAccessConfig(
        bool analyzeTestMethodsEnabled,
        IReadOnlyCollection<string> dataAccessTypeSubstrings,
        IReadOnlyCollection<string> dataAccessMethodPrefixes,
        IReadOnlyCollection<string> bulkMethodSubstrings)
    {
        AnalyzeTestMethodsEnabled = analyzeTestMethodsEnabled;
        DataAccessTypeSubstrings = dataAccessTypeSubstrings;
        DataAccessMethodPrefixes = dataAccessMethodPrefixes;
        BulkMethodSubstrings = bulkMethodSubstrings;
    }

    public static DataAccessConfig GetConfig(SyntaxNodeAnalysisContext context, string ruleId)
    {
        return AnalyzerConfigHelper.GetConfig(context.Options, context.Node.SyntaxTree, ruleId, options => FromOptions(options, ruleId));
    }

    private static DataAccessConfig FromOptions(AnalyzerConfigOptions options, string ruleId)
    {
        var analyzeTestMethodsOption = $"dotnet_diagnostic.{ruleId}.analyze_test_methods";
        var dataAccessTypeSubstringsOption = $"dotnet_diagnostic.{ruleId}.data_access_type_substrings";
        var dataAccessMethodPrefixesOption = $"dotnet_diagnostic.{ruleId}.data_access_method_prefixes";
        var bulkMethodSubstringsOption = $"dotnet_diagnostic.{ruleId}.bulk_method_substrings";

        var analyzeTestMethodsEnabled = options.TryGetValue(analyzeTestMethodsOption, out var testMethodsValue) &&
                                        bool.TryParse(testMethodsValue, out var testMethodsResult) && testMethodsResult;

        var typeSubstrings = AnalyzerConfigHelper.GetList(options, dataAccessTypeSubstringsOption, DataAccessTypeSubstringsDefaults);
        var methodPrefixes = AnalyzerConfigHelper.GetList(options, dataAccessMethodPrefixesOption, DataAccessMethodPrefixesDefaults);
        var bulkSubstrings = AnalyzerConfigHelper.GetList(options, bulkMethodSubstringsOption, BulkMethodSubstringsDefaults);

        return new DataAccessConfig(analyzeTestMethodsEnabled, typeSubstrings, methodPrefixes, bulkSubstrings);
    }
}
