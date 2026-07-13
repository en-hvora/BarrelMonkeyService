# BarrelMonkey.Api

Small ASP.NET Core REST API built for a home-assignment submission. The service exposes CRUD operations for two related entities, `Barrel` and `Monkey`, using local JSON file persistence, request logging, validation, health checks, API-key authentication, and OpenAPI documentation.

## Assignment Coverage

| Requirement | Implementation |
| --- | --- |
| ASP.NET Core on .NET 10 | Project targets `net10.0` |
| Standalone console/self-hosted service | Runs with `dotnet run` and hosts Kestrel directly |
| High-numbered non-admin port | Uses `http://localhost:5107` |
| Two related entity types | `Barrel` and `Monkey` |
| Relationship between entities | One `Barrel` can have many `Monkey` records through `Monkey.BarrelId` |
| Full CRUD operations | `GET`, `POST`, `PUT`, `DELETE` endpoints for both entities |
| Local file persistence | Data saved to `data/barrel-monkey-data.json` |
| Application logging | Request logging middleware plus notable CRUD/validation/not-found logs |
| Health check endpoint | `GET /health` |
| Minimal authentication | API-key header: `X-Api-Key` |
| OpenAPI | `GET /openapi.json` and Swagger UI at `GET /swagger` |

## Technology

- .NET 10
- ASP.NET Core Minimal APIs
- Kestrel self-hosting
- JSON file persistence
- Built-in Microsoft logging
- Built-in health checks

No external database is required.

## Domain Model

The API models a one-to-many relationship:

```text
Barrel 1 ---- many Monkey
```

`Barrel` represents the parent entity.

`Monkey` represents the child entity and stores the parent key in `BarrelId`.

When a barrel is deleted, monkeys assigned to that barrel are also removed. This keeps the local file data consistent and avoids orphaned monkey records.

## Project Structure

```text
BarrelMonkey.Api
  Middleware
    ApiKeyMiddleware.cs
    RequestLoggingMiddleware.cs
  Models
    Barrel.cs
    Monkey.cs
    Requests.cs
    Responses.cs
  Persistence
    AppData.cs
    IDataStore.cs
    JsonFileDataStore.cs
  Properties
    launchSettings.json
  Validation
    BarrelValidator.cs
    MonkeyValidator.cs
    ValidationResult.cs
  BarrelEndpoints.cs
  MonkeyEndpoints.cs
  Program.cs
  appsettings.json
  BarrelMonkey.Api.http
```

## Key Design Choices

`Program.cs` is kept focused on application startup: configuring services, middleware, health checks, Swagger/OpenAPI, and endpoint registration.

`BarrelEndpoints.cs` contains all barrel CRUD endpoints.

`MonkeyEndpoints.cs` contains all monkey CRUD endpoints.

`JsonFileDataStore.cs` handles reading and writing data to the local JSON file. It uses a `SemaphoreSlim` to avoid multiple writes happening at the same time inside the running process.

Validation is separated into validator classes to keep endpoint logic easier to read.

Logging is split into two levels:

- request-level logging in middleware
- business/event logging inside endpoint handlers

## Run The API

From the project folder:

```powershell
cd C:\Users\hiral\OneDrive\Documents\CleanArchitecture\BarrelMonkey.Api
dotnet run
```

The service runs at:

```text
http://localhost:5107
```

Swagger UI:

```text
http://localhost:5107/swagger
```

Health check:

```text
http://localhost:5107/health
```

## Run In Visual Studio 2026

1. Open Visual Studio 2026.
2. Choose **Open a project or solution**.
3. Open `BarrelMonkey.slnx`.
4. Confirm the framework is `.NET 10.0`.
5. Press **F5** or click **Start**.
6. Open `http://localhost:5107/swagger`.

## Authentication

Most API endpoints require a lightweight API key.

Default key:

```text
dev-api-key
```

Send this header with API requests:

```http
X-Api-Key: dev-api-key
```

Public endpoints that do not require the API key:

```text
GET /health
GET /openapi.json
GET /swagger
```

## API Endpoints

Barrels:

```text
GET    /api/barrels
GET    /api/barrels/{id}
POST   /api/barrels
PUT    /api/barrels/{id}
DELETE /api/barrels/{id}
```

Monkeys:

```text
GET    /api/monkeys
GET    /api/monkeys?barrelId={barrelId}
GET    /api/monkeys/{id}
POST   /api/monkeys
PUT    /api/monkeys/{id}
DELETE /api/monkeys/{id}
```

## Example Requests

Create a barrel:

```http
POST http://localhost:5107/api/barrels
X-Api-Key: dev-api-key
Content-Type: application/json

{
  "name": "Training Barrel",
  "material": "Oak",
  "capacity": 12
}
```

Create a monkey:

```http
POST http://localhost:5107/api/monkeys
X-Api-Key: dev-api-key
Content-Type: application/json

{
  "barrelId": "replace-with-a-real-barrel-id",
  "name": "Milo",
  "species": "Capuchin",
  "age": 4
}
```

List monkeys for one barrel:

```http
GET http://localhost:5107/api/monkeys?barrelId=replace-with-a-real-barrel-id
X-Api-Key: dev-api-key
```

The included `BarrelMonkey.Api.http` file can also be used from Visual Studio to test requests.

## Persistence

Data is stored locally in:

```text
data/barrel-monkey-data.json
```

The file is created automatically when the first write occurs.

Example saved shape:

```json
{
  "barrels": [],
  "monkeys": []
}
```

This approach keeps the submission easy to run without SQL Server, Docker, or any external service.

## Logging

The application uses the built-in ASP.NET Core logging system.

Request logging is implemented in `Middleware/RequestLoggingMiddleware.cs`.

Each request logs:

- HTTP method
- request path
- response status code
- elapsed time

Endpoint handlers also log notable events:

- create/update/delete operations
- validation failures
- missing barrel or monkey records
- missing related barrel when creating/updating a monkey
- persistence writes

By default, logs are written to the console and Visual Studio Output window. They are not written to a file in this implementation.

## Validation

Validation is implemented without external packages.

Barrel validation:

- `Name` is required
- `Name` max length is 100
- `Material` is required
- `Material` max length is 80
- `Capacity` must be greater than 0
- `Capacity` cannot be greater than 500

Monkey validation:

- `BarrelId` is required
- `Name` is required
- `Name` max length is 100
- `Species` is required
- `Species` max length is 100
- `Age` cannot be negative
- `Age` cannot be greater than 80

Validation failures return `400 Bad Request`:

```json
{
  "errors": [
    "Name is required.",
    "Capacity must be greater than zero."
  ]
}
```

## Error Handling

The API handles expected application errors with clear HTTP responses:

| Scenario | Response |
| --- | --- |
| Invalid request data | `400 Bad Request` |
| Missing or invalid API key | `401 Unauthorized` |
| Barrel not found | `404 Not Found` |
| Monkey not found | `404 Not Found` |
| Monkey references missing barrel | `404 Not Found` |

Unexpected exception handling is not implemented as a separate global middleware in this small assignment version. That would be a natural next step for a production-ready API.

## Build Verification

The project was verified with:

```powershell
dotnet build BarrelMonkey.Api.csproj
```

Expected result:

```text
Build succeeded.
0 Warning(s)
0 Error(s)
```

## Possible Future Improvements

- Add global exception handling middleware.
- Add unit tests for validators and endpoint behavior.
- Add file-based log output.
- Add optimistic concurrency or record versioning.
- Replace JSON file persistence with a database for multi-instance or production use.
- Generate OpenAPI from endpoint metadata instead of using a static OpenAPI document.

