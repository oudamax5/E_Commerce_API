# E-Commerce Backend API (.NET 9)

A backend E-Commerce Web API built with **.NET 9**, **ASP.NET Core**, and **Entity Framework Core**, structured around **Clean Architecture** with **Repository** and **Unit of Work** patterns, **Redis** response caching, and **Stripe** payment integration.

## Architecture & Layers

- **Domain (`E_Commerce.Domain`)**: Core entities (including Orders), business rules, and abstractions.
- **Application (`E_Commerce.Application`)**: Contracts/interfaces, DTOs, AutoMapper profiles, specifications, and business services (`OrderServices`, `PaymentService`).
- **Infrastructure (`E_Commerce.Infrastructure`)**: EF Core DbContext, Fluent API entity configurations, migrations, Generic Repository & Unit of Work implementations, and Stripe payment gateway integration.
- **API (`E_Commerce.API`)**: Controllers (`OrderController`, `PaymentController`), request/response handling, and custom action filters (`RedisCasheAttribute`).

## Tech Stack

- **Runtime & Framework**: C#, .NET 9, ASP.NET Core Web API
- **ORM & Database**: Entity Framework Core, SQL Server (Migrations, Specifications, Fluent API)
- **Caching**: Redis (distributed caching + custom `ActionFilterAttribute` caching by route & sorted query string)
- **Payments**: Stripe (Payment Intent flow, order payment tracking)
- **Patterns**: Clean Architecture, Repository Pattern, Unit of Work, DTOs, Specifications

## Key Features

- **Order Management**: Order creation, retrieval with specifications, and delivery configuration mapping.
- **Stripe Payment Integration**: Payment intent creation/handling linked to orders.
- **Redis Caching Filter**: Caches `200 OK` object responses in Redis with configurable TTL per endpoint and serves cached JSON directly via `ContentResult`.

## Configuration & Secrets

Keep sensitive values out of source control (e.g., use **User Secrets** in development or environment variables in production):

- Stripe secret/publishable keys and webhook signing secret (`whsec_...`)
- SQL Server connection string
- Redis connection string

> Note: Keep `E_Commerce.API/appsettings.json` free of real secrets or ignored via `.gitignore`.

## Getting Started

1. Restore packages and build:
   ```bash
   dotnet restore
   dotnet build
