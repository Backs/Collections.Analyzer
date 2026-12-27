[![MIT](https://img.shields.io/github/license/Backs/Collections.Analyzer)](LICENSE)
[![Nuget](https://img.shields.io/nuget/v/Collections.Analyzer)](https://www.nuget.org/packages/Collections.Analyzer/)
[![Nuget Downloads](https://img.shields.io/nuget/dt/Collections.Analyzer)](https://www.nuget.org/packages/Collections.Analyzer/)
[![Build and Test](https://github.com/Backs/Collections.Analyzer/actions/workflows/publish.yml/badge.svg)](https://github.com/Backs/Collections.Analyzer/actions)

# Collections.Analyzer

**Collections.Analyzer** is a collection of Roslyn-based analyzers and code fixes for C# projects that detect inefficient collection operations, redundant transformations (such as unnecessary `ToArray()` or `ToList()`), dictionary lookup issues, N+1 query problems, and redundant entity queries for null checks.

---

## Motivation

For more in-depth architectural and performance analysis behind these diagnostics, see:
- [Harmful collection transformations](https://blog.rogatnev.net/posts/2022/01/Harmful-collection-transformations-part-3-collections.html)
- [Hunting the N+1 Query Problem with a Roslyn Analyzer](https://blog.rogatnev.net/posts/en/2026/08/N-Plus-One-Problem.html)

---

## Features

### 🔍 Static Code Analysis
- **In-Memory Micro-Optimizations**: Identifies redundant allocations and conversions (`ToArray()`, `ToList()`, missing capacity hints).
- **Algorithmic Optimizations**: Detects linear searches in loops and suggests indexing via `Dictionary` or `HashSet`/`FrozenSet`.
- **I/O & Database Optimization**: Spots N+1 query patterns in loops and redundant database roundtrips.

![Code fix string](https://raw.githubusercontent.com/Backs/Collections.Analyzer/master/Documentation/img/string-example-2.png)

### 💡 Automated Code Fixes
Where applicable, automatic code fixes allow you to apply the suggested optimization with a single click in your IDE (Visual Studio, Rider, VS Code).

![Code fix enumerable](https://raw.githubusercontent.com/Backs/Collections.Analyzer/master/Documentation/img/enumerable-example-1.gif)

---

## Diagnostics Rules

| Rule | Title | Severity | Code Fix | Description |
| :--- | :--- | :---: | :---: | :--- |
| [CI0001](Documentation/CI0001.md) | Redundant string conversion | `Info` | ✅ Yes | Redundant string conversion to `char[]` or `List<char>` |
| [CI0002](Documentation/CI0002.md) | Redundant array conversion | `Info` | ✅ Yes | Redundant `ToArray()` method call on an array |
| [CI0003](Documentation/CI0003.md) | Redundant enumerable conversion | `Info` | ✅ Yes | Redundant `ToArray()` or `ToList()` call on types implementing `IEnumerable` |
| [CI0004](Documentation/CI0004.md) | Inefficient `List<char>` constructor | `Info` | ✅ Yes | String parameter for `List<char>` constructor is better with `ToCharArray()` call |
| [CI0005](Documentation/CI0005.md) | Inefficient collection item count | `Info` | ✅ Yes | Use `Count()` / `Length` / `Count` directly instead of `ToArray().Length` |
| [CI0006](Documentation/CI0006.md) | Collection initializer without capacity | `Info` | ✅ Yes | Set initial capacity when collection size is known |
| [CI0007](Documentation/CI0007.md) | `Any()` used on concurrent collection | `Info` | ✅ Yes | Use `IsEmpty` property instead of `Any()` on thread-safe collections |
| [CI0008](Documentation/CI0008.md) | Consider HashSet/FrozenSet for `Contains` | `Info` | ✅ Yes | Array/List `Contains` is $O(N)$. `HashSet<T>` or `FrozenSet<T>` provides $O(1)$ lookups |
| [CI0009](Documentation/CI0009.md) | Set List capacity from source collection | `Info` | ✅ Yes | Pre-allocate `List<T>` capacity based on the source collection in loop additions |
| [CI0010](Documentation/CI0010.md) | Consider Dictionary for lookups | `Warning` | ❌ No | Lookups in loops/LINQ without indexing lead to $O(N \times M)$. Use `Dictionary` for $O(N+M)$ |
| [CI0011](Documentation/CI0011.md) | Potential N+1 Query Problem | `Warning` | ❌ No | Avoid calling data access methods in loops or LINQ based on iteration variables |
| [CI0012](Documentation/CI0012.md) | Redundant entity query for null check | `Warning` | ❌ No | Avoid fetching full entity from database solely to verify existence (null check) |

---

## Installation

Install the NuGet package directly into your project:

```shell
dotnet add package Collections.Analyzer
```

Or add a package reference in your `.csproj`:

```xml
<PackageReference Include="Collections.Analyzer" Version="1.0.0" PrivateAssets="all" />
```

### Solution-Wide Installation

To enable analysis across all projects in your solution, add a `Directory.Build.props` file to your repository root:

```xml
<Project>
  <ItemGroup>
    <PackageReference Include="Collections.Analyzer" Version="1.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>
</Project>
```

---

## Configuration

Some analyzers (such as `CI0011` and `CI0012`) support customization via `.editorconfig`:

```ini
[*.cs]
# Data access naming conventions for N+1 and Entity Null Check detection
dotnet_diagnostic.CI0011.data_access_type_substrings = Repository,Service,Client,Context,Store,Dao
dotnet_diagnostic.CI0011.data_access_method_prefixes = Get,Find,Fetch,Load,Query,Read,Select
dotnet_diagnostic.CI0011.bulk_method_substrings = Batch,Bulk,Many,List,Range,All
dotnet_diagnostic.CI0011.analyze_test_methods = false
```

---

## License

This project is licensed under the [MIT License](LICENSE).