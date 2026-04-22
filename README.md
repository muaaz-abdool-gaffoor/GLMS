# GLMS — Global Logistics Management System
### PROG7311 — Part 2 | ST10443760

## Overview
The Global Logistics Management System (GLMS) is an enterprise-grade ASP.NET Core MVC application built for TechMove Logistics. It manages clients, freight contracts, and service requests while integrating live currency conversion and PDF document handling.

---

## Tech Stack
- **Framework:** ASP.NET Core MVC (.NET 9)
- **Database:** SQL Server via Entity Framework Core 9
- **Testing:** xUnit with Moq
- **External API:** ExchangeRate-API (USD → ZAR)

---

## Design Patterns Implemented
| Pattern | Purpose |
|---|---|
| Factory Method | Creates contracts based on service level (Standard, Express, Premium) |
| Observer | Notifies system of contract status changes (logging + expiry alerts) |
| Strategy | Pluggable validation rules for service request creation |

---

## Features
- ✅ Client management (CRUD)
- ✅ Contract management with status workflow (Draft → Active → Expired → On Hold)
- ✅ LINQ filtering by date range and status
- ✅ Service request creation with contract validation
- ✅ Live USD → ZAR currency conversion via external API
- ✅ PDF signed agreement upload and download
- ✅ 20 unit tests covering currency math, file validation, and edge cases

---

## Getting Started

### Prerequisites
- Visual Studio 2022
- .NET 9 SDK
- SQL Server (LocalDB is fine)

### Setup
1. Clone the repository
2. Open `GLMS.sln` in Visual Studio
3. Update the connection string in `appsettings.json` if needed
4. In Package Manager Console (Default Project: GLMS.Web):