## 1.0.0
- Rebalanced diagnostic severity:
  - Micro-optimization rules (`CI0001`–`CI0009`) set to `Info` to avoid breaking builds with `TreatWarningsAsErrors`.
  - Algorithmic and I/O issue rules (`CI0010`–`CI0012`) set to `Warning`.
- Added `helpLinkUri` to all diagnostic descriptors (`CI0001`–`CI0012`) pointing to documentation on GitHub.
- Pinned `Microsoft.CodeAnalysis.*` dependencies to `4.8.0` for full compatibility with .NET 8 LTS SDK, Visual Studio 2022 v17.8+, and Rider.
- Removed external `System.Collections.Immutable` dependency to avoid `TypeLoadException` across different Roslyn host processes.
- Improved `CI0008` (ArrayContainsToHashSet): supported `struct`, `record`, `this.` member access, and conditional accesses (`?.Contains`).
- Enriched NuGet package metadata (PackageTags, MIT license expression, package icon `icon.png`, description).
- Added GitHub Actions workflow step for automated GitHub Releases on `v*` tags.
- Updated documentation and README with a comprehensive diagnostics table and configuration guide.

## 0.3.4
- Fixed `CI0008` (ArrayContainsToHashSet) in C# 14 / .NET 10 environments where `array.Contains(...)` resolves to `System.MemoryExtensions.Contains` instead of `System.Linq.Enumerable.Contains` due to first-class span conversions.

## 0.3.3
- Added [CI0012](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0012.md): Diagnostic to detect redundant entity queries from data access layers when an entity is fetched solely for a null check instead of using a lightweight existence check (like `Any` or `Exists`).
- Added support for `.editorconfig` configuration for CI0012 (`data_access_type_substrings`, `data_access_method_prefixes`, `bulk_method_substrings`, and `analyze_test_methods`).

## 0.3.2
- Added alternative CodeFix for `CI0008` (ArrayContainsToHashSet) allowing replacement of arrays with `FrozenSet<T>` (`System.Collections.Frozen`) when supported by the target .NET version (.NET 8+).
- Added support for C# 12+ Collection Expressions (`[item1, item2, ...]`) across analyzers and code fixes:
  - `CI0008` (ArrayContainsToHashSet): Support array declarations initialized with collection expressions when detecting `Contains()` calls, and preserving collection expression syntax in code fixes.
  - `CI0006` (ListInitializer): Updated collection element counting and initializer handling.
  - `ExpressionExtensions`: Added `FindCollectionInitializer` and `GetCollectionElementCount` to support modern syntax.

## 0.3.1
- Fixed `ArgumentException` (An item with the same key has already been added) in `AnalyzerConfigHelper` due to race condition when accessing configuration cache from multiple threads.

## 0.3.0
- Added [CI0011](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0011.md): Diagnostic to detect potential N+1 Query Problems in loops and LINQ expressions.
- Added support for `.editorconfig` configuration for CI0011 (data access type substrings, method prefixes, bulk method substrings, and test method analysis).
- Improved analyzer performance by implementing configuration caching.
- Excluded static methods and bulk/batch methods from CI0011 analysis to reduce false positives.
- General documentation updates and refactorings.

## 0.2.15
Added [CI0010](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0010.md): Diagnostic to suggest using `Dictionary` for lookups in collections inside loops or LINQ chains. This optimizes performance from O(N*M) to O(N+M).

## 0.2.14
Added [CI0009](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0009.md): Diagnostic to suggest initialize `List<T>` capacity with the size of a source collection.

## 0.2.13
Added [CI0008](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0008.md): Diagnostic to suggest using HashSet instead of an array for `Contains` operations. `HashSet` provides O(1) lookup performance compared to O(n) for arrays.

## 0.2.12.1
Concurrent collections improvements.

## 0.2.12
Added concurrent collections diagnostic [CI0007](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0007.md)

## 0.2.11
Added collection initializer diagnostic to [CI0006](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0006.md)

## 0.2.8.1
Fix variable initializer.

## 0.2.8
Added variable initializer diagnostic to [CI0003](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0003.md)

## 0.2.7.1:
Fix object initializer diagnostic.

## 0.2.7:

Added object initializer diagnostic to [CI0003](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0003.md)

## 0.2.6:

Added property diagnostic to [CI0003](https://github.com/Backs/Collections.Analyzer/blob/master/Documentation/CI0003.md)
