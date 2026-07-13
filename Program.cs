using BarrelMonkey.Api;
using BarrelMonkey.Api.Middleware;
using BarrelMonkey.Api.Persistence;

var builder = WebApplication.CreateBuilder(args);


builder.WebHost.UseUrls("http://localhost:5107");
builder.Services.AddSingleton<IDataStore, JsonFileDataStore>();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Request logging middleware
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("RequestLogging");
    logger.LogInformation("HTTP {Method} {Path} started", context.Request.Method, context.Request.Path);

    await next();

    logger.LogInformation("HTTP {Method} {Path} completed with {StatusCode}",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode);
});

// API Key middleware
app.UseMiddleware<ApiKeyMiddleware>();

app.MapHealthChecks("/health");
app.MapGet("/openapi.json", () => Results.Content(OpenApiDocument.Json, "application/json"))
    .AllowAnonymous();
app.MapGet("/swagger", () => Results.Content(OpenApiDocument.SwaggerHtml, "text/html"))
    .AllowAnonymous();

var api = app.MapGroup("/api");

api.MapBarrelEndpoints();
api.MapMonkeyEndpoints();

app.Run();

static partial class OpenApiDocument
{
    public const string SwaggerHtml = """
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Barrel Monkey API</title>
  <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@5/swagger-ui.css">
</head>
<body>
  <div id="swagger-ui"></div>
  <script src="https://unpkg.com/swagger-ui-dist@5/swagger-ui-bundle.js"></script>
  <script>
    window.onload = () => SwaggerUIBundle({ url: '/openapi.json', dom_id: '#swagger-ui' });
  </script>
</body>
</html>
""";

    public const string Json = """
{
  "openapi": "3.0.3",
  "info": {
    "title": "Barrel Monkey API",
    "version": "1.0.0",
    "description": "Small ASP.NET Core service with CRUD endpoints for related Barrel and Monkey entities."
  },
  "servers": [
    {
      "url": "http://localhost:5107"
    }
  ],
  "components": {
    "securitySchemes": {
      "ApiKeyAuth": {
        "type": "apiKey",
        "in": "header",
        "name": "X-Api-Key"
      }
    },
    "schemas": {
      "CreateBarrelRequest": {
        "type": "object",
        "required": ["name", "material", "capacity"],
        "properties": {
          "name": { "type": "string" },
          "material": { "type": "string" },
          "capacity": { "type": "integer", "format": "int32" }
        }
      },
      "CreateMonkeyRequest": {
        "type": "object",
        "required": ["barrelId", "name", "species", "age"],
        "properties": {
          "barrelId": { "type": "string", "format": "uuid" },
          "name": { "type": "string" },
          "species": { "type": "string" },
          "age": { "type": "integer", "format": "int32" }
        }
      },
      "BarrelResponse": {
        "type": "object",
        "properties": {
          "id": { "type": "string", "format": "uuid" },
          "name": { "type": "string" },
          "material": { "type": "string" },
          "capacity": { "type": "integer", "format": "int32" },
          "monkeyCount": { "type": "integer", "format": "int32" },
          "createdAt": { "type": "string", "format": "date-time" },
          "updatedAt": { "type": "string", "format": "date-time" }
        }
      },
      "MonkeyResponse": {
        "type": "object",
        "properties": {
          "id": { "type": "string", "format": "uuid" },
          "barrelId": { "type": "string", "format": "uuid" },
          "name": { "type": "string" },
          "species": { "type": "string" },
          "age": { "type": "integer", "format": "int32" },
          "createdAt": { "type": "string", "format": "date-time" },
          "updatedAt": { "type": "string", "format": "date-time" }
        }
      }
    }
  },
  "security": [
    {
      "ApiKeyAuth": []
    }
  ],
  "paths": {
    "/health": {
      "get": {
        "summary": "Service health",
        "security": [],
        "responses": {
          "200": { "description": "Healthy" }
        }
      }
    },
    "/api/barrels": {
      "get": {
        "summary": "List barrels",
        "responses": {
          "200": { "description": "Barrels returned" }
        }
      },
      "post": {
        "summary": "Create barrel",
        "requestBody": {
          "required": true,
          "content": {
            "application/json": {
              "schema": { "$ref": "#/components/schemas/CreateBarrelRequest" }
            }
          }
        },
        "responses": {
          "201": { "description": "Barrel created" },
          "400": { "description": "Invalid request" }
        }
      }
    },
    "/api/barrels/{id}": {
      "get": {
        "summary": "Get barrel by id",
        "parameters": [{ "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }],
        "responses": {
          "200": { "description": "Barrel returned" },
          "404": { "description": "Barrel not found" }
        }
      },
      "put": {
        "summary": "Update barrel",
        "parameters": [{ "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }],
        "requestBody": {
          "required": true,
          "content": {
            "application/json": {
              "schema": { "$ref": "#/components/schemas/CreateBarrelRequest" }
            }
          }
        },
        "responses": {
          "200": { "description": "Barrel updated" },
          "400": { "description": "Invalid request" },
          "404": { "description": "Barrel not found" }
        }
      },
      "delete": {
        "summary": "Delete barrel and its monkeys",
        "parameters": [{ "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }],
        "responses": {
          "204": { "description": "Barrel deleted" },
          "404": { "description": "Barrel not found" }
        }
      }
    },
    "/api/monkeys": {
      "get": {
        "summary": "List monkeys",
        "parameters": [{ "name": "barrelId", "in": "query", "required": false, "schema": { "type": "string", "format": "uuid" } }],
        "responses": {
          "200": { "description": "Monkeys returned" }
        }
      },
      "post": {
        "summary": "Create monkey",
        "requestBody": {
          "required": true,
          "content": {
            "application/json": {
              "schema": { "$ref": "#/components/schemas/CreateMonkeyRequest" }
            }
          }
        },
        "responses": {
          "201": { "description": "Monkey created" },
          "400": { "description": "Invalid request" },
          "404": { "description": "Barrel not found" }
        }
      }
    },
    "/api/monkeys/{id}": {
      "get": {
        "summary": "Get monkey by id",
        "parameters": [{ "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }],
        "responses": {
          "200": { "description": "Monkey returned" },
          "404": { "description": "Monkey not found" }
        }
      },
      "put": {
        "summary": "Update monkey",
        "parameters": [{ "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }],
        "requestBody": {
          "required": true,
          "content": {
            "application/json": {
              "schema": { "$ref": "#/components/schemas/CreateMonkeyRequest" }
            }
          }
        },
        "responses": {
          "200": { "description": "Monkey updated" },
          "400": { "description": "Invalid request" },
          "404": { "description": "Monkey or barrel not found" }
        }
      },
      "delete": {
        "summary": "Delete monkey",
        "parameters": [{ "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }],
        "responses": {
          "204": { "description": "Monkey deleted" },
          "404": { "description": "Monkey not found" }
        }
      }
    }
  }
}
""";
}
