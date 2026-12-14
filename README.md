# Clean Architecture Template for .NET

[![NuGet](https://img.shields.io/nuget/v/My.CleanArchitecture.Pack?label=NuGet&logo=nuget)](https://www.nuget.org/packages/My.CleanArchitecture.Pack)
[![NuGet Downloads](https://img.shields.io/nuget/dt/My.CleanArchitecture.Pack?label=Downloads)](https://www.nuget.org/packages/My.CleanArchitecture.Pack)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A lightweight **`dotnet new` template** for ASP.NET Core Web API applications built on Clean Architecture (Onion Architecture). It generates a four-layer solution with project references and dependency injection already wired up, and no sample code to delete.

Supports .NET 8, .NET 9, .NET 10 (default) and .NET 11.

## Quick Start

```bash
# Install the template
dotnet new install My.CleanArchitecture.Pack

# Create a solution
dotnet new clean-onion -n MyProject

# Run the API
cd MyProject
dotnet run --project MyProject.Api
```

The API listens on `http://localhost:5068`. It has no endpoints until you add your first controller, so `/` returns 404. In the Development environment the API description is available at:

| Target framework | URL |
|---|---|
| .NET 9, .NET 10, .NET 11 | `http://localhost:5068/openapi/v1.json` (OpenAPI document) |
| .NET 8 | `http://localhost:5068/swagger` (Swagger UI) |

## Choosing the Target Framework

Use the `--Framework` option (the name is case-sensitive):

```bash
dotnet new clean-onion -n MyProject --Framework net11.0
```

| Value | Target framework | End of support |
|---|---|---|
| `net11.0` | .NET 11 | November 2028 |
| `net10.0` (default) | .NET 10 LTS | November 2028 |
| `net9.0` | .NET 9 | Ended November 2026 |
| `net8.0` | .NET 8 LTS | Ended November 2026 |

You need the [.NET SDK](https://dotnet.microsoft.com/download) for the chosen framework or a newer one. For example, the .NET 10 SDK builds `net8.0`, `net9.0` and `net10.0` projects. Running the API also requires the matching ASP.NET Core runtime.

## Generated Solution

```
MyProject/
├── MyProject.sln
├── MyProject.Core/
│   └── MyProject.Core.csproj
├── MyProject.Application/
│   ├── Extensions.cs                  # AddApplication()
│   └── MyProject.Application.csproj
├── MyProject.Infrastructure/
│   ├── Extensions.cs                  # AddInfrastructure(), UseInfrastructure()
│   └── MyProject.Infrastructure.csproj
└── MyProject.Api/
    ├── Program.cs
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── MyProject.Api.http
    ├── MyProject.Api.csproj
    └── Properties/
        └── launchSettings.json
```

### Layers

| Layer | Responsibility | References |
|---|---|---|
| **Core** | Entities, value objects, domain events and domain abstractions | None |
| **Application** | Use cases, DTOs and service interfaces | Core |
| **Infrastructure** | Persistence, external APIs, messaging and other implementations | Application, Core |
| **Api** | Controllers, middleware and application startup | Application, Infrastructure |

Dependencies point inwards: Core and Application know nothing about Infrastructure or Api.

### Where to Add Your Code

- **Application services**: register them in `AddApplication()` in `MyProject.Application/Extensions.cs`.
- **Databases, HTTP clients and other integrations**: register them in `AddInfrastructure()` in `MyProject.Infrastructure/Extensions.cs`.
- **Infrastructure middleware**: add it in `UseInfrastructure()` in the same file.
- **Controllers**: add them to `MyProject.Api`; `Program.cs` already registers and maps them.

## Managing the Template

| Action | Command |
|---|---|
| Show template options | `dotnet new clean-onion --help` |
| Update all installed templates | `dotnet new update` |
| Uninstall | `dotnet new uninstall My.CleanArchitecture.Pack` |

## Local Development

To try out changes to the template, install it straight from the repository root:

```bash
dotnet new install .
dotnet new clean-onion -n MyProject -o ../MyProject
```

Run `dotnet new uninstall .` from the same directory to remove it.

## Contributing

Issues and pull requests are welcome. CI generates and builds a solution for every supported framework with warnings treated as errors.

See [CHANGELOG.md](CHANGELOG.md) for the version history.

## License

Created by **Awahir** and licensed under the [MIT License](LICENSE).
