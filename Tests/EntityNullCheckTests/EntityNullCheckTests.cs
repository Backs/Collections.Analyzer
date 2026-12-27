using System;
using System.Threading.Tasks;
using Collections.Analyzer.Diagnostics.CI0012;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Tests.EntityNullCheckTests;

[TestFixture]
public class EntityNullCheckTests : CSharpAnalyzerTest<EntityNullCheckAnalyzer, DefaultVerifier>
{
    [Test]
    [TestCase("EntityNullCheck1.cs")]
    [TestCase("EntityNullCheck2.cs")]
    [TestCase("EntityNullCheck3.cs")]
    [TestCase("EntityNullCheck4.cs")]
    [TestCase("EntityNullCheck5.cs")]
    [TestCase("EntityNullCheck6.cs")]
    [TestCase("EntityNullCheck7.cs")]
    [TestCase("EntityNullCheck8.cs")]
    [TestCase("EntityNullCheck9.cs")]
    [TestCase("EntityNullCheck10.cs")]
    [TestCase("EntityNullCheck11.cs")]
    [TestCase("EntityNullCheck12.cs")]
    [TestCase("EntityNullCheck13.cs")]
    [TestCase("EntityNullCheck24.cs")]
    public Task ShouldWarn(string fileName)
    {
        var code = ResourceReader.ReadFromFile(fileName);

        return EntityNullCheckVerifier.VerifyAnalyzerAsync(code);
    }

    [Test]
    [TestCase("EntityNullCheck14.cs")]
    [TestCase("EntityNullCheck15.cs")]
    [TestCase("EntityNullCheck16.cs")]
    [TestCase("EntityNullCheck17.cs")]
    [TestCase("EntityNullCheck18.cs")]
    [TestCase("EntityNullCheck19.cs")]
    [TestCase("EntityNullCheck21.cs")]
    [TestCase("EntityNullCheck22.cs")]
    [TestCase("EntityNullCheck23.cs")]
    [TestCase("EntityNullCheck25_NoMarkup.cs")]
    [TestCase("EntityNullCheck26_NoMarkup.cs")]
    public Task ShouldNotWarn(string fileName)
    {
        var code = ResourceReader.ReadFromFile(fileName);

        return EntityNullCheckVerifier.VerifyAnalyzerAsync(code, DiagnosticResult.EmptyDiagnosticResults);
    }

    [Test]
    [TestCase("EntityNullCheck25.cs", "dotnet_diagnostic.CI0012.data_access_type_substrings = Service")]
    [TestCase("EntityNullCheck26.cs", "dotnet_diagnostic.CI0012.data_access_method_prefixes = Fetch")]
    public Task CustomConfiguration_ShouldWarn(string fileName, string editorConfigSetting)
    {
        var code = ResourceReader.ReadFromFile(fileName);

        var test = new CSharpAnalyzerTest<EntityNullCheckAnalyzer, DefaultVerifier>
        {
            TestCode = code,
        };

        test.TestState.AnalyzerConfigFiles.Add(
            ("/.editorconfig", $"is_global = true{Environment.NewLine}{editorConfigSetting}")
        );

        return test.RunAsync();
    }

    [Test]
    public Task TestMethod_ByDefault_ShouldNotWarn()
    {
        return VerifyTestMethodAsync();
    }

    [Test]
    public Task TestMethod_WhenEnabledViaEditorConfig_ShouldWarn()
    {
        return VerifyTestMethodAsync(
            "dotnet_diagnostic.CI0012.analyze_test_methods = true",
            [DiagnosticResult.CompilerWarning("CI0012").WithSpan(11, 13, 11, 30).WithArguments("Get")]
        );
    }

    private static Task VerifyTestMethodAsync(string? editorConfig = null, DiagnosticResult[]? expectedDiagnostics = null)
    {
        var code = ResourceReader.ReadFromFile("EntityNullCheck20.cs");

        var test = new CSharpAnalyzerTest<EntityNullCheckAnalyzer, DefaultVerifier>
        {
            TestCode = code,
            ReferenceAssemblies = ReferenceAssemblies.Net.Net80
        };

        test.TestState.AdditionalReferences.Add(typeof(TestAttribute).Assembly.Location);

        if (editorConfig != null)
        {
            test.TestState.AnalyzerConfigFiles.Add(
                ("/.editorconfig", $"is_global = true{Environment.NewLine}{editorConfig}")
            );
        }

        if (expectedDiagnostics != null)
        {
            test.ExpectedDiagnostics.AddRange(expectedDiagnostics);
        }

        return test.RunAsync();
    }
}
