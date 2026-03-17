# .NET Property API

A showpiece ASP.NET Core minimal API starter for property listings and lead capture. This repo strengthens the portfolio with enterprise-friendly .NET service design that pairs naturally with the serverless and React projects.

![Preview](docs/assets/preview.svg)

## Stack

- .NET 8 minimal API
- C# records for domain models
- Swagger-ready service surface

## Highlights

- concise API endpoints for health, listings, and lead capture
- clean domain model using immutable records
- test project scaffold using xUnit

## Architecture

```mermaid
flowchart LR
	A[Client App] --> B[ASP.NET Minimal API]
	B --> C[Listings Endpoint]
	B --> D[Lead Capture Endpoint]
	C --> E[Domain Models]
	D --> E
```

## Local Run

```bash
dotnet restore
dotnet run
dotnet test
```
