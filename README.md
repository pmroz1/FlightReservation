# Flight Reservation

Flight reservation system built with **Clean Architecture** on **.NET 10**.

## Architecture

```
Domain → Application → Infrastructure → API
```

| Layer | Purpose |
|-------|---------|
| **Domain** | Entities, value objects, domain events |
| **Application** | CQRS commands/queries (MediatR), validation, mapping |
| **Infrastructure** | EF Core + PostgreSQL, external services |
| **API** | Controllers, JWT auth, middleware |

## Tech Stack

- .NET 10 / ASP.NET Core Web API
- MediatR 12.4.0 (CQRS)
- EF Core 10.0.0 + Npgsql
- AutoMapper 13.0.1
- FluentValidation
- JWT Authentication + BCrypt

## Getting Started

```bash
dotnet restore
dotnet run --project FlightReservation.API
```

Swagger UI available at `https://localhost:5001/swagger` in development.

## Testing

```bash
dotnet test
```