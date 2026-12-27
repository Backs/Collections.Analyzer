# AGENTS.md: Collections.Analyzer

This file is intended to help AI agents and human developers quickly understand the project structure, architectural patterns, conventions, and rules for making changes.

> **CRITICAL INSTRUCTION**: You **MUST** update this file (`AGENTS.md`) whenever significant changes are made to the project (e.g., adding or modifying diagnostics, introducing shared helpers, altering code style conventions, changing test strategies, or updating configuration and release workflows).

---

## Project Overview

`Collections.Analyzer` is a collection of Roslyn analyzers (diagnostics) and code fixes for C#. The project detects inefficient collection manipulations, redundant transformations (e.g., unnecessary `ToArray()` or `ToList()`), dictionary lookup issues, N+1 query patterns, redundant entity queries for null checks, and other performance/correctness concerns, suggesting optimized alternatives where appropriate.

Diagnostics range from `CI0001` to `CI0012`:
- `CI0001` – `CI0009`: Micro-optimizations for collection, string, and array transformations (severity: `Info`).
- `CI0010`: Dictionary lookup optimizer for loops / LINQ (severity: `Warning`).
- `CI0011`: N+1 Query Problem analyzer (loops / LINQ accessing data access methods, severity: `Warning`).
- `CI0012`: Entity Null Check analyzer (redundant entity fetching solely to check for null / existence, severity: `Warning`).

All diagnostic descriptors must include `helpLinkUri` pointing to `https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CIxxxx.md`.

---

## Technology Stack

- **Language & Compiler**: C# (modern C# features, collection expressions `[]`, file-scoped namespaces), Roslyn (`Microsoft.CodeAnalysis`).
- **Target Frameworks**:
  - `netstandard2.0`: Core logic for analyzers and code fixes (`Collections.Analyzer`, `Collections.Analyzer.CodeFixes`) for compatibility with Visual Studio, Rider, and MSBuild.
  - `net8.0`, `net9.0`, `net10.0`: Tests, examples, and benchmarks.
- **Testing Framework**: NUnit + `Microsoft.CodeAnalysis.CSharp.Analyzer.Testing` / `Microsoft.CodeAnalysis.CSharp.CodeFix.Testing`.
- **Benchmarks**: BenchmarkDotNet.

---

## Solution Structure

- **`Collections.Analyzer/`**: Core diagnostics library.
  - `Diagnostics/`: Subfolders for individual diagnostics (`CI0001/` to `CI0012/`).
  - `Diagnostics/Shared Helpers`:
    - `DataAccessHelper.cs`: Identifies data access types, methods, and bulk parameters.
    - `DataAccessConfig.cs`: Reads and encapsulates `.editorconfig` options for data access rules.
    - `TestMethodHelper.cs`: Detects if code resides inside unit test methods (NUnit, xUnit, MSTest, etc.).
    - `AnalyzerConfigHelper.cs`: Generic helper for reading and caching `.editorconfig` options per syntax tree.
    - `ExpressionExtensions.cs`, `StringExtensions.cs`: Syntax tree and symbol inspection helpers.
    - `Categories.cs`: Diagnostic category constants (`Performance`, `Design`, etc.).
  - `Resources.resx` / `Resources.ru.resx` / `Resources.Designer.cs`: Localized diagnostic titles, messages, and descriptions (English and Russian).
  - `AnalyzerReleases.Shipped.md` / `AnalyzerReleases.Unshipped.md`: Roslyn release tracking for shipped and unshipped rules.
  - `Collections.Analyzer.csproj`: Project file containing `<PackageVersion>` and NuGet packaging properties.
- **`Collections.Analyzer.CodeFixes/`**: Code fix implementations.
  - `Diagnostics/CIxxxx/`: `CodeFixProvider` implementations for corresponding diagnostics (if applicable).
- **`Tests/`**: Unit test project.
  - Test classes organized by diagnostic (e.g., `EntityNullCheckTests/`, `NPlusOneQueryTests/`, `DictionaryLookupTests/`).
  - `Resources/`: `.cs` code snippets used by tests. Marked with `{|CIxxxx:...|}` annotations for verifiers.
    - *Note*: Test resource files are included via wildcard in `Tests.csproj`; do not add them individually to the `.csproj`.
- **`Documentation/`**: Markdown documentation for every diagnostic (`Documentation/CIxxxx.md`) and catalog index (`Documentation/Diagnostics.md`).
- **`Examples/`**: Practical code examples demonstrating bad vs. good patterns for each diagnostic topic (`Examples/<Topic>/...`).
- **`Benchmarks/`**: Performance benchmarks justifying the diagnostics.

---

## Instructions for Solving Tasks & Adding Diagnostics

### 1. Adding a New Diagnostic
1. **Identifier**: Pick the next available `CIxxxx` ID from `Documentation/Diagnostics.md`.
2. **Analyzer Class**:
   - Create class in `Collections.Analyzer/Diagnostics/CIxxxx/`.
   - Inherit from `DiagnosticAnalyzer` and decorate with `[DiagnosticAnalyzer(LanguageNames.CSharp)]`.
   - Apply syntax-based early filtering (e.g. method name / prefix check) before calling expensive semantic operations (`GetSymbolInfo`, `AnalyzeDataFlow`).
3. **Localization**:
   - Add entries (`CIxxxxTitle`, `CIxxxxMessageFormat`, `CIxxxxDescription`) to both `Resources.resx` (English) and `Resources.ru.resx` (Russian).
4. **Release Tracking**:
   - Register the new rule in `Collections.Analyzer/AnalyzerReleases.Unshipped.md`.

### 2. Adding a Code Fix (When Applicable)
1. Create a provider in `Collections.Analyzer.CodeFixes/Diagnostics/CIxxxx/`.
2. Inherit from `CodeFixProvider`, implement `RegisterCodeFixesAsync` and `FixableDiagnosticIds`.
3. Note: Some diagnostics (e.g., `CI0011`, `CI0012`) are warning-only and intentionally do not have automatic code fixes when alternative methods might not exist.

### 3. Writing Unit Tests
1. Create a test class in `Tests/<DiagnosticName>Tests/`.
2. Place test source files in `Tests/Resources/<DiagnosticName>/`.
3. Use `ResourceReader.ReadFromFile()` to load test code and pass to the verifier.
4. Avoid code duplication: use parameterized NUnit tests (`[TestCase("ResourceName")]`) where possible.
5. Cover:
   - Positive cases (warning expected).
   - Negative cases (valid code, excluded contexts, test methods when excluded).
   - Custom `.editorconfig` options when applicable.

### 4. Updating Documentation and Examples
1. Create `Documentation/CIxxxx.md` following existing templates (description, examples, configurable options).
2. Update `Documentation/Diagnostics.md`.
3. Add runnable code examples in `Examples/<Topic>/<Topic>.cs`.
4. Update `README.md` if the diagnostic represents a major feature.
5. Update `CHANGELOG.md` under the appropriate version section.

### 5. Releasing a Version
1. Bump `<PackageVersion>` in `Collections.Analyzer/Collections.Analyzer.csproj`.
2. Move unreleased rules from `AnalyzerReleases.Unshipped.md` to `AnalyzerReleases.Shipped.md` under `## Release X.Y.Z`.
3. Ensure `AnalyzerReleases.Unshipped.md` has an empty table header ready for future rules.
4. Update `CHANGELOG.md` with release notes.

---

## Codebase Conventions & Best Practices

- **Namespaces**: Use file-scoped namespaces (`namespace Collections.Analyzer.Diagnostics;`).
- **Collection Expressions**: Use C# collection expressions `[]` for arrays, sets, and lists (e.g., `string[] prefixes = ["Read", "Get"];`, `SupportedDiagnostics = [Rule];`).
- **Readability with LINQ**: Prefer clean, expressive LINQ methods (`Any`, `Select`, `OfType`, etc.) over verbose manual loops.
- **Visibility Modifiers**: In `internal` classes, declare methods and properties as `public` unless they are private helper members.
- **Cancellation Tokens**: Always pass `cancellationToken` down through semantic model queries and symbol lookups.
- **Resilience**: Diagnostics must never throw unhandled exceptions during analysis. Always guard against `null` symbols, nodes, and syntax roots.
- **Performance**: Always perform cheap syntax tree checks first before requesting semantic model data or data flow analysis.
