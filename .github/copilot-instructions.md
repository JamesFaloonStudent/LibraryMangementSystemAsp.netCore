# Copilot Instructions

## Build, test, and lint commands

- SDK: .NET 10 (`global.json` pins `10.0`).
- Restore all projects:
  - `dotnet restore .\faloonj_991728135_library_labs.slnx`
- Build all projects:
  - `dotnet build .\faloonj_991728135_library_labs.slnx -v minimal`
- Run tests:
  - `dotnet test .\Tests\Tests.csproj -v minimal`
- Run one test (repository test):
  - `dotnet test .\Tests\Tests.csproj --no-build --filter "FullyQualifiedName=Tests.RepositoryTests.GetUserByEmail_ReturnsExpectedUser"`
- Run one test (controller test):
  - `dotnet test .\Tests\Tests.csproj --no-build --filter "FullyQualifiedName=Tests.EquipmentControllerTests.GetById_ReturnsOk_WhenEquipmentExists"`
- No dedicated lint/format command is configured in this repository.

If build/test fails with `MSB3021`/`MSB3027` on `jf_assigment_1.exe`, stop the currently running `jf_assigment_1` process first (the output binary is locked while the app is running).

## High-level architecture

The solution (`faloonj_991728135_library_labs.slnx`) has three projects:

1. `jf_assigment_1` (ASP.NET Core MVC web app): UI layer plus shared domain/data code.
2. `IT_ASSET_API` (ASP.NET Core API): API surface for auth, users, equipment checkout, and notifications.
3. `Tests` (xUnit): repository-level tests against EF Core InMemory.

Shared core lives in `jf_assigment_1` and is reused by both app hosts:

- `Database/LibraryMangementDbContext` + EF Core migrations for SQL Server.
- Identity user/roles (`User : IdentityUser<int>`, `AppRoles`).
- Repository interfaces/implementations in `Services/`.
- Shared entities (`Book`, `BorrowRecord`, `Equipment`, `Load`, `Notification`).

`IT_ASSET_API` references `jf_assigment_1` directly and uses the shared DbContext/models/services in API controllers.

Authentication is cookie-based across both hosts, with separate cookies:

- MVC frontend cookie (`LibraryFrontend.Auth`) configured in `jf_assigment_1/Security/SecurityExtensions.cs`.
- API cookie (`ITAssetApi.Auth`) configured in `IT_ASSET_API/Program.cs`.

`jf_assigment_1` calls `IT_ASSET_API` over HTTP (`ApiSettings:BaseUrl`) via `HttpClient`. Account/profile/equipment flows forward incoming `Cookie` headers to API requests and relay API `Set-Cookie` headers back to the browser so frontend and API auth sessions stay aligned.

Both app hosts call `LibraryMangementDataSeed.PopulateData(app)` on startup. This runs migrations and seeds books, roles, and default IT admin credentials from `IdentitySeed` config.

The test project (`Tests`) is integration-style at repository/controller level using EF Core InMemory (`UseInMemoryDatabase`) and direct controller/repository instantiation instead of web-hosted test servers.

## Key conventions in this repository

- Keep existing identifier spellings when extending code (for example `LibraryMangement*`, `IEquimentRepostiory`, `AddEquiment`). These names are used consistently across interfaces, implementations, DI registration, and controllers.
- Auth is cookie-based (Identity cookies), not JWT. For MVC-to-API authenticated calls, preserve the existing cookie pass-through pattern.
- Role checks are centralized around `AppRoles.ITAdmin` and `AppRoles.Employee`; use those constants in `[Authorize(Roles = ...)]`.
- User identity key type is `int`, but claim values are read as strings and converted where needed (`ClaimTypes.NameIdentifier`).
- Shared domain/data/service code belongs in `jf_assigment_1` and is reused by API and tests through project references; avoid duplicating entities/repositories in `IT_ASSET_API`.
- API base URL usage is conventionally read with fallback and `TrimEnd('/')` before building endpoint URLs.
