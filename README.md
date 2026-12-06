# FeCore

The shared libraries that [Ecosystem](https://github.com/FeFilingsLLC/Ecosystem) is built on: file and
environment access, protobuf helpers and clients, Linux and Windows host abstraction, mathematics,
graphing, data access, and the packaging that produces the NuGet packages the harness consumes.

| Package | What it gives you |
|---|---|
| `Fe.Core` | the base types, results and conventions everything else shares |
| `Fe.Data` | data access and repositories |
| `Fe.Environment` | environment and host discovery |
| `Fe.FileManager`, `Fe.FileSystemRepository` | file-system abstractions and a repository over one |
| `Fe.Linux`, `Fe.Attributes` | the host-specific layer the services resolve their paths and ports through |
| `Fe.Graphs`, `Fe.Mathematics` | graph and numeric helpers |
| `Fe.InferenceClient` | the client side of a model endpoint |
| `Fe.Proto`, `Fe.EC2Manager`, `Fe.Ecosystem` | protobuf support, cloud and ecosystem helpers |
| `Fe.MauiLib`, `Fe.Maui.Nuget`, `Fe.Nuget` | the packaging that turns these into consumable packages |

## Building

.NET **8 SDK**, any platform:

```bash
dotnet build FeCore.sln -c Release     # 16 projects
```

Four projects are in the tree but **not** in the solution, because they do not build in the source they
came from:

| Project | Why it is out |
|---|---|
| `Fe.Win`, `Fe.Win.Nuget` | target **.NET Framework 4.8** — Windows-only; build with `dotnet pack` on a Windows runner |
| `Fe.MauiLib`, `Fe.Maui.Nuget` | target `net8.0-android34.0` — need the `android` workload |
| `Fe.MachineLearning` (+ tests) | depends on generated `Fe.Proto.MachineLearning` types that are not in this tree |
| `Fe.MachineLearning.UnitTests` | needs generated `Fe.Proto.MachineLearning` types that are not in this tree |

**Tests run in CI**: `Fe.Core.UnitTests` and `Fe.Mathematics.UnitTests` were repaired (both had been
broken for a long time — one referenced a `SB.Mathematics` project that no longer exists anywhere, the
other lost its `using` along with it) and now execute on every push. Coverage is thin: two tests. One file,
`MatrixTests.cs`, is excluded from compilation because it asserts that `matrix * vector` returns a
`Vector` while the current API returns a `double`; which behaviour is intended is the owner's call, so it
is kept in the tree with the exclusion documented in the project file rather than bent to fit.

## Status: pre-release

The source is being brought across from the private tree these libraries were developed in. Until it
lands, this repository is a placeholder: **it does not build yet**, and the package list above describes
what will be here rather than what is here today.

## Relationship to Ecosystem

Ecosystem consumes these as **packages**, built from this repository. The two are released together: a
harness release names the FeCore version it was built against, and a change here that alters a public
type is a breaking change for it.

## Licence

**Apache-2.0** — see [`LICENSE`](LICENSE). It includes an express patent grant, which is the clause that
lets a company embed these libraries without a legal review of every contributor.
