# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]
### Added
- .NET 11 support (`--Framework net11.0`); .NET 10 LTS remains the default
### Changed
- Updated `Microsoft.AspNetCore.OpenApi` to 10.0.16 (.NET 10) and 9.0.23 (.NET 9); removes the vulnerable transitive `Microsoft.OpenApi` 2.0.0 (GHSA-v5pm-xwqc-g5wc)
- Core layer has no external dependencies; removed `AddCore()` (Core holds no DI registrations)
- Application layer no longer references the ASP.NET Core shared framework; it depends only on `Microsoft.Extensions.*.Abstractions` versioned per target framework (built into the base framework on .NET 11, so not referenced there)
- Controller registration moved from Infrastructure to Api (`Program.cs`); removed redundant `UseRouting()`
### Fixed
- Projects generated with `--Framework net8.0` failed to compile (`AddOpenApi`/`MapOpenApi` do not exist in .NET 8); .NET 8 now uses Swashbuckle

## [1.0.4] - 2026-06-01
### Changed
- Limited generated template output to the four Clean Architecture projects
- Excluded repository, package, and build artifacts from generated projects

## [1.0.3] - 2026-05-03
### Added
- .NET 10 LTS support (default target framework)

### Changed
- Updated NuGet package versions for all supported frameworks
- .NET 10 is now the default framework when scaffolding a new project

## [1.0.2] - 2026-02-28
### Added
- .NET 8 support alongside .NET 9

## [1.0.1] - 2026-02-25

### Added
- `README.nuget.md` – dedicated README displayed on nuget.org package page
- `PackageReadmeFile` property in `CleanArchitecture.Template.csproj` pointing to `README.nuget.md`

### Changed
- Excluded `README.nuget.md` from template content so it is not scaffolded into generated projects

## [1.0.0] - 2026-02-23

### Added
- Initial release of the Clean Architecture (`clean-onion`) dotnet new template
- Four-layer solution structure: Core, Application, Infrastructure, Api
- Dependency Injection extensions (`AddCoreServices`, `AddApplicationServices`, `AddInfrastructureServices`) in each layer
- ASP.NET Core 9 Web API entry point with OpenAPI (Swagger) support in Development
- Nullable reference types enabled by default

[Unreleased]: https://github.com/Kamil-Matusz/CleanArchitecture/compare/3ffb517...HEAD
[1.0.4]: https://github.com/Kamil-Matusz/CleanArchitecture/compare/b1c9743...3ffb517
[1.0.3]: https://github.com/Kamil-Matusz/CleanArchitecture/compare/e39f64c...b1c9743
[1.0.2]: https://github.com/Kamil-Matusz/CleanArchitecture/compare/470d9aa...e39f64c
[1.0.1]: https://github.com/Kamil-Matusz/CleanArchitecture/compare/30b31e1...470d9aa
[1.0.0]: https://github.com/Kamil-Matusz/CleanArchitecture/tree/30b31e1