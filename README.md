# GHA-CI-L03-BuildEngineeringLab
Requires .NET 10 SDK. Run dotnet restore, dotnet build --no-restore, dotnet test --no-build.
Run API: dotnet run --project src/Catalog.Api --no-build -- --urls http://localhost:5080
Endpoints: /health, /api/catalog, /api/catalog/1. Expected: six passing tests.
SDK pinning and CI workflow are intentionally deferred. Runtime validation pending.
