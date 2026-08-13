# GLMS — Grant Lifecycle Management System

GLMS is a full-stack web application built to manage the lifecycle of research grants, 
covering applications, claims, approvals, and administrative workflows for TechMove Logistics.

## Overview

The system consists of an ASP.NET Core MVC front-end and a JWT-authenticated REST API 
running alongside it. Having both an MVC interface and a REST API in the same solution 
means the application can serve traditional browser-based users while also exposing data 
programmatically for potential integrations. The application is containerised using Docker 
Compose, removing environment-specific setup issues and making the project straightforward 
to run consistently across machines.

## My Role

Full-stack developer — contributed to MVC functionality, REST API development, design 
pattern implementation, Docker containerisation, and integration testing.

## Features

- Grant application submission and management
- Claims and approval workflow
- JWT-authenticated REST API
- Live USD → ZAR currency conversion via ExchangeRate-API
- PDF signed agreement upload and download
- LINQ-based filtering by date range and status
- Docker Compose containerisation
- Role-based access to grant data

## Design Patterns

| Pattern | Purpose |
|---|---|
| Factory Method | Controlled object creation across grant and contract types |
| Observer | Event-driven notifications for contract status changes and expiry alerts |
| Strategy | Pluggable, interchangeable validation logic for service request processing |

These patterns were applied deliberately to keep the codebase maintainable and extensible 
rather than relying on conditional logic scattered across the application.

## Testing

28 integration tests covering API endpoints and end-to-end application behaviour, including 
currency conversion logic, file validation, and edge cases across the grant workflow.

## Tech Stack

C# · ASP.NET Core MVC · Entity Framework Core · SQL Server · JWT · Docker · 
Docker Compose · REST API · xUnit · ExchangeRate-API
