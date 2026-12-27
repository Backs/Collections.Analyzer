using System.Threading.Tasks;
using Collections.Analyzer.CodeFixes;
using Collections.Analyzer.Diagnostics.CI0001;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Tests.StringTests;

public class RedundantStringToArrayConversionTests : CSharpCodeFixTest<StringToArrayDiagnostic,
    RemoveRedundantMethodCallCodeFix, DefaultVerifier>
{
    [Test]
    public Task ForeachToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("ForeachStringToArray.cs");

        return RedundantStringToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantStringToArrayConversionVerifier.Diagnostic().WithSpan(12, 31, 12, 44));
    }

    [Test]
    public Task ForeachToCharArrayTest()
    {
        var code = ResourceReader.ReadFromFile("ForeachStringToCharArray.cs");

        return RedundantStringToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantStringToArrayConversionVerifier.Diagnostic().WithSpan(10, 31, 10, 48));
    }

    [Test]
    public Task SelectToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("SelectStringToArray.cs");

        return RedundantStringToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantStringToArrayConversionVerifier.Diagnostic().WithSpan(11, 26, 11, 39));
    }

    [Test]
    public Task GetStringSelectToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("GetStringSelectToArray.cs");

        return RedundantStringToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantStringToArrayConversionVerifier.Diagnostic().WithSpan(10, 26, 10, 47));
    }

    [TestCase("ForeachStringToArrayBefore.cs", "ForeachStringToArrayAfter.cs")]
    [TestCase("ForeachStringToListBefore.cs", "ForeachStringToListAfter.cs")]
    [TestCase("ForeachStringToCharArrayBefore.cs", "ForeachStringToCharArrayAfter.cs")]
    [TestCase("GetStringToCharArraySelectBefore.cs", "GetStringToCharArraySelectAfter.cs")]
    public Task CodeFixesTest(string before, string after)
    {
        var code = ResourceReader.ReadFromFile(before);
        var fixedCode = ResourceReader.ReadFromFile(after);

        return RedundantStringToArrayConversionVerifier.VerifyCodeFixAsync(code, fixedCode);
    }
}