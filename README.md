# OrderKit - CS_VNET10_SDKMSBUILD_PAKET_MONO

One branch of the C# tool-evaluation corpus. Test **data**, not a product: tool
execution is not part of the build, and evaluation happens later.

## Branch

`CS_VNET10_SDKMSBUILD_PAKET_MONO`

## Cell

| Axis | Value |
|---|---|
| Bundler | SDK-style MSBuild |
| Package manager | Paket |
| Architecture | Monolith |

Projects:

- `OrderKit` (`src/OrderKit`)

## Target framework

`net10.0` - .NET 10

The top of the corpus: current LTS, supported to 10 November 2028, and the highest C# version the pinned SDK can compile. The SDK moved once, at net9; this family needs no further move. packages.config remains dead -- six of the 24 cells impossible, seven families running.

## Language version

C# 14.0, taken as the default of the target framework. `LangVersion` is deliberately
never written to any project file, which is what keeps the family axis one number
instead of two.

The domain layer is written to that language subset exactly, and the lock is
verified by execution rather than asserted:

```
csc -langversion:14.0   ->  clean
csc -langversion:13.0   ->  error CS8025: Feature 'async function' is not available
```

## Supported tools

8 of the 19 tools in the roster are expected to fire on this branch (on a host that
reaches NuGet; see `dataset.json` `expectations.expectationsAssume`). The rest exit
3 (cannot run here) or 4 (absent from this host), each with its reason in both
`trigger.json` and `dataset.json`.

**A tool that does not fire is a result, not a failure.** What a family with *no*
firing tools cannot do is distinguish "correctly detected nothing" from "the scan
never ran" - so the source-level tools below are the built-in negative control:

- Lizard
- jscpd
- Semgrep
- PyDriller
- git log --numstat

| Tool | Status | Why |
|---|---|---|
| Lizard | active | Python tokeniser. Class B: own parser, never loads a compiler, so the TFM is irrelevant  |
| jscpd | active | Node, own tokeniser. Class B. |
| Dolos | not-installed | Node, tree-sitter C# grammar. Class B, and the sheet's declaration ('C# language-version |
| Semgrep | active | Python, tree-sitter C# grammar. Class B. |
| Opengrep | not-installed | Standalone binary, absent from this host. Class B when present. NOTE: the sheet declares |
| Trivy | not-installed | Standalone Go binary, absent from this host. Class C: reads manifests/lockfiles. |
| PyDriller | active | Python, reads git only. Class C: never touches the source language. |
| git log --numstat | active | stdlib git. Class C. Counts Co-authored-by trailers, not just the author field -- the Ty |
| diff-cover | skipped | Class C: reads Cobertura/OpenCover XML. No coverage report can be produced on this famil |
| Roslyn analyzers (cognitive complexity) | not-installed | The sheet says 'Roslyn', which is a compiler platform, not a package. Resolved here to S |
| Roslyn SAST analyzers | not-installed | The sheet says 'roslyn sast', also not a package. Resolved here to SecurityCodeScan + Mi |
| Roslyn SemanticModel.AnalyzeDataFlow | not-installed | PROPOSED REPAIR, not in the source sheet. The sheet assigns Data Flow to Stryker.NET, a  |
| dotnet list package --vulnerable | active | Reads the Paket-restored project assets and reports the planted pins (BouncyCastle, Newtonsoft.Json, System.Net.Http, System.Text.RegularExpressions). |
| Coverlet | active | coverlet.collector is restored by Paket (group Tests); `dotnet test --collect:"XPlat Code Coverage"` writes coverage.cobertura.xml. |
| AltCover | not-installed | Declares .NET Framework 2.0+ via a net20 recorder, so it is the one coverage tool in the |
| MiniCover | skipped | MiniCover 3.10.0 declares .NET SDK 8.0/9.0/10.0 only -- verified against its own MiniCov |
| Stryker.NET | skipped | Requires an SDK-style project and a modern SDK to run. Also: the sheet makes it primary  |
| OpenTelemetry (.NET) + OTLP exporter | not-installed | STATUS CHANGED AT THIS FAMILY, for the same reason as Coverlet: netstandard2.0 clears at |
| unilyze | active | Real tool (github.com/bigdra50/unilyze, MIT, v0.6.1) -- not absent. Verified: live cyclomatic/cognitive comp |
## Build

Packages are restored by [Paket](https://fsprojects.github.io/Paket/) (`paket.dependencies`,
`paket.lock`, one `paket.references` per project). The tool is pinned in
`.config/dotnet-tools.json`, and `.paket/Paket.Restore.targets` is imported by each
project, so a plain restore is enough:

```text
dotnet tool restore
dotnet restore OrderKit.sln
dotnet build OrderKit.sln -c Release --no-restore
```

Restore will not succeed on a host where NuGet is unreachable; see `dataset.json`
`blockedHosts`. After changing a package, run `dotnet paket install` and commit
`paket.lock`.

The planted vulnerable pins live in the default Paket group (`OrderKit`). The test
packages live in `group Tests`, where `Newtonsoft.Json` is 13.0.3 only because the
test host crashes on the planted 9.0.1.

## Test

```text
dotnet test OrderKit.sln
```

243 NUnit tests, all passing. Coverage:

```text
dotnet test OrderKit.sln --collect:"XPlat Code Coverage"
```

## Planted metric data

| Data | Where | Feeds |
|---|---|---|
| Analysis fixtures (complexity, lint, dead code, call graph, nested paths) | `src/OrderKit/Analysis/` (see its README) | Lizard, unilyze, Roslyn analyzers, coverage tools |
| Data for the 47 retired metrics | `src/OrderKit/Analysis/RetiredMetrics/`, `RETIRED-METRICS.md` | the retired metric rows, once they are re-activated |
| Weak cryptography and tainted flows | `src/OrderKit/WeakCrypto.cs`, `src/OrderKit/InputSanitizer.cs` | SAST tools |
| Infrastructure as code (Terraform, CloudFormation, ARM, Kubernetes) | `infra/` | IaC security and access control |
| Duplicate processors | `src/OrderKit/DuplicateProcessorA.cs`, `DuplicateProcessorB.cs` | jscpd |
| Planted vulnerable packages | `paket.dependencies`, `PLANTED-CVES.md` | dependency and SCA tools |
| Scan scopes for the hosted workers | `.testable/` | churn, SAST and def-use scopes |
| Tests with deliberate gaps | `tests/OrderKit.Tests/` | coverage, mutation and test-quality metrics |
| CI | `.github/workflows/ci.yml`, `.github/dependabot.yml` | CI and dependency-monitoring metrics |

## Tool data folders

This repo carries only `Tool Triggering (Synthetic Data)` from testable-platform/csharp-corpus's original per-branch task-data folders.

| Folder | What it holds |
|---|---|
| `Tool Triggering (Synthetic Data)` | 19 folders of planted data, one per runner, written to trigger its tool at this family's language version. Each folder's `DATA.md` says what is planted and what a correct run should measure, and its `trigger.json` names the runner. |

**This repo's own folder contains no project
manifest** -- no `.csproj`, `.sln`, `packages.config` or lockfile. One there
would make the platform treat the folder as a project of its own and run the
whole roster against it.

The repository holds C# source only. It carries no shell or Python scripts: a `.py`
file makes the platform detect a Python project and run its Python tools as well.

## Tool entry points

The harness is the C# console project `ToolRunner/` (one runner per tool under
`ToolRunner/Tools/`). It lives in **its own repository**, not in this one, which keeps
its `.csproj` out of the platform's scan of this repo. The `runner` paths in each
`trigger.json` are relative to that repository. Point it at a checkout of this repo
with `REPO_ROOT`:

```text
export REPO_ROOT=/path/to/pure-csharp
dotnet run --project ToolRunner                     # banner
dotnet run --project ToolRunner -- --verify         # every runner present
dotnet run --project ToolRunner -- --run            # run them all, compare to dataset.json
dotnet run --project ToolRunner -- --check          # cross-file consistency audit
```

## What is expected to fire

`dataset.json` asserts the answer rather than describing it, so a platform that
reports nothing for a given tool can be *proven* correct instead of assumed correct.
Every runner's expected exit code is recorded there, and
`ToolRunner --run` exits **2** if any tool produces a result the dataset
does not already record - a new finding, as distinct from a measurement.
