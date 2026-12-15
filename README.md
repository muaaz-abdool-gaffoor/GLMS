# GLMS: Global Logistics Management System

> **Case study:** [portfolio](https://muaaz-abdool-gaffoor.github.io/projects/glms.html) · **Demo:** [video](https://youtu.be/-l9TQYxfTjQ)

<img src="docs/screenshots/glms-1.webp" width="49%"> <img src="docs/screenshots/glms-2.webp" width="49%">

GLMS manages clients, freight contracts and the service requests raised against them for TechMove, a logistics company. An ASP.NET Core MVC front end talks to a separate JWT-secured REST API, and the whole system (web app, API and SQL Server) runs with one Docker Compose command.

## Features

- Client, contract and service request management
- Contract lifecycle from Draft to Active to Expired, with service requests blocked on expired or on-hold contracts
- JWT-authenticated REST API with Swagger documentation
- Live USD to ZAR conversion through ExchangeRate-API
- Signed agreement upload and download (PDF)
- Filtering contracts by date range and status with LINQ

## Design patterns

| Pattern | Used for |
|---|---|
| Factory Method | Creating Standard, Express and Premium contracts by service level |
| Observer | Contract status change notifications and expiry alerts |
| Strategy | Pluggable contract validation rules |

## Tech stack

ASP.NET Core MVC and Web API · Entity Framework Core · SQL Server · JWT · Docker Compose · xUnit and Moq

## Tests

28 automated tests in `GLMS.Tests`: unit tests for currency conversion and file validation, validation tests for the contract workflow rules, and integration tests against the live API endpoints.

```bash
dotnet test
```

## Running it

With Docker:

```bash
docker compose up --build
```

The web app is on http://localhost:5001, the API on http://localhost:5000 (Swagger at `/swagger`) and SQL Server on port 1434. The credentials in `docker-compose.yml` and `appsettings.json` are local development values only.

Without Docker, open `GLMS.Web.sln` in Visual Studio, set `GLMS.API` and `GLMS.Web` as startup projects and run.
