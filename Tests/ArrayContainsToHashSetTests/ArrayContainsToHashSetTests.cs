using System;
using System.Threading.Tasks;
using Collections.Analyzer.CodeFixes;
using Collections.Analyzer.Diagnostics.CI0008;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Tests.ArrayContainsToHashSetTests;

[TestFixture]
public class ArrayContainsToHashSetTests : CSharpCodeFixTest<
    ArrayContainsToHashSetDiagnostic, ArrayContainsToHashSetCodeFix, DefaultVerifier>
{
    [Test]
    public Task LocalVariableImplicitArray_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains1.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(7, 13, 7, 20).WithArguments("numbers", "int"));
    }
    
    [Test]
    public Task MinArrayLength_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains1.cs");

        var test = new CSharpCodeFixTest<ArrayContainsToHashSetDiagnostic, ArrayContainsToHashSetCodeFix, DefaultVerifier>
        {
            TestCode = code,
        };
        
        test.TestState.AnalyzerConfigFiles.Add(
            ("/.editorconfig", $"is_global = true{Environment.NewLine}dotnet_diagnostic.CI0008.min_items_count = 5")
        );

        test.ExpectedDiagnostics.Add(
            ArrayContainsVerifier.Diagnostic().WithSpan(7, 13, 7, 20).WithArguments("numbers", "int")
        );
        
        return test.RunAsync();
    }

    [Test]
    public Task MinArrayLength_ShouldNotWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains1.cs");

        var test = new CSharpCodeFixTest<ArrayContainsToHashSetDiagnostic, ArrayContainsToHashSetCodeFix, DefaultVerifier>
        {
            TestCode = code,
        };
        
        test.TestState.AnalyzerConfigFiles.Add(
            ("/.editorconfig", $"is_global = true{Environment.NewLine}dotnet_diagnostic.CI0008.min_items_count = 10")
        );

        return test.RunAsync();
    }

    [Test]
    public Task FieldExplicitArray_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains2.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(5, 28, 5, 34).WithArguments("_list2", "int"));
    }

    [Test]
    public Task FieldCollectionInitializer_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains3.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(5, 28, 5, 34).WithArguments("_list2", "int"));
    }

    [Test]
    public Task PropertyImplicitArray_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains4.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(5, 18, 5, 23).WithArguments("List3", "int"));
    }

    [Test]
    public Task ArrayWithIndexAccess_ShouldNotWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains5.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, DiagnosticResult.EmptyDiagnosticResults);
    }

    [Test]
    public Task ArrayWithModification_ShouldNotWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains6.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, DiagnosticResult.EmptyDiagnosticResults);
    }

    [Test]
    public Task ArrayWithoutContains_ShouldNotWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains7.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, DiagnosticResult.EmptyDiagnosticResults);
    }

    [Test]
    public Task LocalVariableCollectionExpression_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains8.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(7, 15, 7, 22).WithArguments("numbers", "int"));
    }

    [Test]
    public Task ThisFieldContains_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains9.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(5, 28, 5, 34).WithArguments("_list2", "int"));
    }

    [Test]
    public Task ThisPropertyContains_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains10.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(5, 18, 5, 23).WithArguments("List3", "int"));
    }

    [Test]
    public Task StructFieldContains_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains11.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(5, 28, 5, 34).WithArguments("_list2", "int"));
    }

    [Test]
    public Task RecordPropertyContains_ShouldWarn()
    {
        var code = ResourceReader.ReadFromFile("ArrayContains12.cs");

        return ArrayContainsVerifier
            .VerifyAnalyzerAsync(code, ArrayContainsVerifier.Diagnostic().WithSpan(5, 18, 5, 23).WithArguments("List3", "int"));
    }

    [Test]
    [TestCase("ArrayContainsBefore1.cs", "ArrayContainsAfter1.cs")]
    [TestCase("ArrayContainsBefore2.cs", "ArrayContainsAfter2.cs")]
    [TestCase("ArrayContainsBefore3.cs", "ArrayContainsAfter3.cs")]
    [TestCase("ArrayContainsBefore4.cs", "ArrayContainsAfter4.cs")]
    [TestCase("ArrayContainsBefore5.cs", "ArrayContainsAfter5.cs")]
    [TestCase("ArrayContainsBefore6.cs", "ArrayContainsAfter6.cs")]
    [TestCase("ArrayContainsBefore7.cs", "ArrayContainsAfter7.cs")]
    [TestCase("ArrayContainsBefore8.cs", "ArrayContainsAfter8.cs")]
    [TestCase("ArrayContainsBefore9.cs", "ArrayContainsAfter9.cs")]
    [TestCase("ArrayContainsBefore11.cs", "ArrayContainsAfter11.cs")]
    public Task CodeFixesTest(string before, string after)
    {
        var code = ResourceReader.ReadFromFile(before);
        var fixedCode = ResourceReader.ReadFromFile(after);

        return ArrayContainsVerifier.VerifyCodeFixAsync(code, fixedCode);
    }
}