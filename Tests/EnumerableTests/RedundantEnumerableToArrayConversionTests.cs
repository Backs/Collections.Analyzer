using System.Threading.Tasks;
using Collections.Analyzer.CodeFixes;
using Collections.Analyzer.Diagnostics.CI0003;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Tests.EnumerableTests;

public class RedundantEnumerableToArrayConversionTests : CSharpCodeFixTest<
    RedundantEnumerableToArrayDiagnostic,
    RemoveRedundantMethodCallCodeFix, DefaultVerifier>
{
    [Test]
    public Task EnumerableMethodToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("EnumerableMethodToArray.cs");

        return RedundantEnumerableToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantEnumerableToArrayConversionVerifier.Diagnostic().WithSpan(12, 20, 12, 34));
    }
        
    [Test]
    public Task AsyncEnumerableMethodToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("AsyncEnumerableMethodToArray.cs");

        return RedundantEnumerableToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantEnumerableToArrayConversionVerifier.Diagnostic().WithSpan(15, 20, 15, 34));
    }
        
    [Test]
    public Task AsyncValueTaskEnumerableMethodToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("AsyncEnumerableMethodToArray2.cs");

        return RedundantEnumerableToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantEnumerableToArrayConversionVerifier.Diagnostic().WithSpan(13, 20, 13, 34));
    }
        
    [Test]
    public Task EnumerablePropertyToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("EnumerablePropertyToArray.cs");

        return RedundantEnumerableToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantEnumerableToArrayConversionVerifier.Diagnostic().WithSpan(11, 20, 11, 33));
    }

    [Test]
    public Task GetSetToArrayTest()
    {
        var code = ResourceReader.ReadFromFile("GetSetToArray.cs");

        return RedundantEnumerableToArrayConversionVerifier
            .VerifyAnalyzerAsync(code, RedundantEnumerableToArrayConversionVerifier.Diagnostic().WithSpan(10, 20, 10, 38));
    }
}