# Clean Architecture Template for .NET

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

The API listens on `http://localhost:5068`. It has no endpoints until you add your first controller. In the Development environment the API description is available at `/openapi/v1.json` (.NET 9 and newer) or `/swagger` (.NET 8).

## Choosing the Target Framework

Use the `--Framework` option (the name is case-sensitive) with `net11.0`, `net10.0` (default), `net9.0` or `net8.0`:

```bash
dotnet new clean-onion -n MyProject --Framework net11.0
```

You need the [.NET SDK](https://dotnet.microsoft.com/download) for the chosen framework or a newer one. Microsoft ended support for .NET 8 and .NET 9 in November 2026, so prefer .NET 10 or .NET 11 for new projects.

## Layers

| Project | Responsibility | References |
|---|---|---|
| **MyProject.Core** | Entities, value objects, domain events and domain abstractions | None |
| **MyProject.Application** | Use cases, DTOs and service interfaces | Core |
| **MyProject.Infrastructure** | Persistence, external APIs, messaging and other implementations | Application, Core |
| **MyProject.Api** | Controllers, middleware and application startup | Application, Infrastructure |

Register application services in `AddApplication()` and integrations in `AddInfrastructure()`. Each method is in its project's `Extensions.cs`.

## Updating and Uninstalling

```bash
# Update all installed templates
dotnet new update

# Uninstall this template
dotnet new uninstall My.CleanArchitecture.Pack
```

## Links

- [Source code](https://github.com/Kamil-Matusz/CleanArchitecture)
- [Changelog](https://github.com/Kamil-Matusz/CleanArchitecture/blob/main/CHANGELOG.md)
- [MIT License](https://github.com/Kamil-Matusz/CleanArchitecture/blob/main/LICENSE)
