using System.Threading.Tasks;
using Collections.Analyzer.CodeFixes;
using Collections.Analyzer.Diagnostics.CI0003;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Tests.ArrayTests;

[TestFixture]
public class ObjectInitializerTests : CSharpCodeFixTest<RedundantEnumerableToArrayDiagnostic,
    RemoveRedundantMethodCallCodeFix, DefaultVerifier>
{
    [Test]
    public Task ObjectInitializerTest()
    {
        var code = ResourceReader.ReadFromFile("ObjectInitializer.cs");

        return ObjectInitializerVerifier
            .VerifyAnalyzerAsync(code, ObjectInitializerVerifier.Diagnostic().WithSpan(15, 30, 15, 61), ObjectInitializerVerifier.Diagnostic().WithSpan(16, 30, 16, 61));
    }
        
    [Test]
    [TestCase("ObjectInitializerBefore.cs", "ObjectInitializerAfter.cs")]
    public Task CodeFixesTest(string before, string after)
    {
        var code = ResourceReader.ReadFromFile(before);
        var fixedCode = ResourceReader.ReadFromFile(after);

        return ObjectInitializerVerifier.VerifyCodeFixAsync(code, fixedCode);
    }
}