using Collections.Analyzer.Diagnostics.CI0012;
using Microsoft.CodeAnalysis.Testing;

namespace Tests.EntityNullCheckTests;

public class EntityNullCheckVerifier : AnalyzerVerifier<
    EntityNullCheckAnalyzer,
    EntityNullCheckTests,
    DefaultVerifier>
{
}
