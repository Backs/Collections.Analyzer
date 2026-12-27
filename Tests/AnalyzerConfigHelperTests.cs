using System.Threading.Tasks;
using Collections.Analyzer.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using NUnit.Framework;

namespace Tests;

[TestFixture]
public class AnalyzerConfigHelperTests
{
    private class TestAnalyzerConfigOptions : AnalyzerConfigOptions
    {
        public override bool TryGetValue(string key, out string? value)
        {
            value = null;
            return false;
        }
    }

    private class TestAnalyzerConfigOptionsProvider : AnalyzerConfigOptionsProvider
    {
        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => new TestAnalyzerConfigOptions();
        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => new TestAnalyzerConfigOptions();
        public override AnalyzerConfigOptions GlobalOptions => new TestAnalyzerConfigOptions();
    }

    [Test]
    public void GetConfig_ParallelCalls_ShouldNotThrow()
    {
        var syntaxTree = CSharpSyntaxTree.ParseText("class C {}");
        var options = new AnalyzerOptions(default, new TestAnalyzerConfigOptionsProvider());

        Parallel.For(0, 1000, _ =>
        {
            AnalyzerConfigHelper.GetConfig(options, syntaxTree, _ => 1);
        });
    }

    [Test]
    public void GetConfig_DifferentTypes_ShouldNotConflict()
    {
        var syntaxTree = CSharpSyntaxTree.ParseText("class C {}");
        var options = new AnalyzerOptions(default, new TestAnalyzerConfigOptionsProvider());

        var result1 = AnalyzerConfigHelper.GetConfig(options, syntaxTree, _ => 1);
        var result2 = AnalyzerConfigHelper.GetConfig(options, syntaxTree, _ => "string");

        Assert.That(result1, Is.EqualTo(1));
        Assert.That(result2, Is.EqualTo("string"));
    }

    [Test]
    public void GetConfig_DifferentKeys_ShouldNotConflict()
    {
        var syntaxTree = CSharpSyntaxTree.ParseText("class C {}");
        var options = new AnalyzerOptions(default, new TestAnalyzerConfigOptionsProvider());

        var result1 = AnalyzerConfigHelper.GetConfig(options, syntaxTree, "CI0011", _ => "rule11");
        var result2 = AnalyzerConfigHelper.GetConfig(options, syntaxTree, "CI0012", _ => "rule12");

        Assert.That(result1, Is.EqualTo("rule11"));
        Assert.That(result2, Is.EqualTo("rule12"));
    }

    private class DictionaryAnalyzerConfigOptions : AnalyzerConfigOptions
    {
        private readonly System.Collections.Generic.Dictionary<string, string> _values;

        public DictionaryAnalyzerConfigOptions(System.Collections.Generic.Dictionary<string, string> values)
        {
            _values = values;
        }

        public override bool TryGetValue(string key, out string? value) => _values.TryGetValue(key, out value);
    }

    [Test]
    public void GetList_WithEmptyAndWhitespaceEntries_FiltersThemOut()
    {
        var options = new DictionaryAnalyzerConfigOptions(new System.Collections.Generic.Dictionary<string, string>
        {
            ["test_option"] = "Repo, , Handler,   "
        });

        var result = AnalyzerConfigHelper.GetList(options, "test_option", ["Default"]);

        Assert.That(result, Is.EqualTo((string[])["Repo", "Handler"]));
    }

    [Test]
    public void GetList_WithOnlyWhitespace_ReturnsDefaults()
    {
        var options = new DictionaryAnalyzerConfigOptions(new System.Collections.Generic.Dictionary<string, string>
        {
            ["test_option"] = " , ,   "
        });

        var result = AnalyzerConfigHelper.GetList(options, "test_option", ["Default"]);

        Assert.That(result, Is.EqualTo((string[])["Default"]));
    }
}
