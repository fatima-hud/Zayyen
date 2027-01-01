# Zayyen — Backend

REST API for a multi-store fashion marketplace. Store owners manage their stores and products, customers shop from several stores in one cart, and drivers deliver the orders.

## Tech stack

- ASP.NET Core Web API (C#)
- CQRS with MediatR
- FluentValidation (runs as a MediatR pipeline behavior)
- Entity Framework Core
- ASP.NET Core Identity with access and refresh tokens
- SignalR for complaint chat
- Swagger / OpenAPI

## Architecture

| Project | Responsibility |
|---|---|
| `Zayyen.Api` (API) | Controllers, SignalR hub, DI and middleware |
| `Zayyen.Application` | Commands, queries, handlers, validators, DTOs, repository interfaces |
| `Zayyen.Core` | Entities, enums, `Result` types |
| `Zayyen.Infrastructure` | EF Core and repository implementations |

Each operation has its own folder:

```
Zayyen.Application/
└── Carts/
    ├── Commands/
    │   └── AddItem/
    │       ├── AddCartItemCommand.cs
    │       ├── AddCartItemCommandHandler.cs
    │       └── AddCartItemCommandValidator.cs
    └── Queries/
        └── GetCart/
            ├── GetCartQuery.cs
            └── GetCartQueryHandler.cs
```

Request flow: `Controller → MediatR → ValidationBehavior → Handler → Repository`.

## Features

- Authentication: registration, email confirmation with OTP, login, token refresh, password reset
- Store requests and approval by the super admin
- Products, colors, sizes, images, discounts and inventory alerts
- Search, filtering and outfit suggestions
- Cart, checkout, delivery fee estimation and order tracking
- Driver assignment and location updates
- Comments, ratings and store following
- Complaints with real-time chat
- Dashboards for store owners and the super admin

## Roles

| Role | Access |
|---|---|
| Customer | Shopping, orders, store requests, complaints |
| `Admin` | Store owner: manages their own stores |
| `Driver` | Assigned deliveries |
| `SuperAdmin` | Users, roles, categories, store requests, settings |

## Getting started

### Requirements

- .NET SDK (version set in the `.csproj` files)
- The database server configured for EF Core
- `dotnet-ef` tool

### Setup

```bash
git clone <repository-url>
cd <repository-folder>
dotnet restore
```

Set the connection string, token settings and email settings in `appsettings.Development.json` or with `dotnet user-secrets`. **Never commit secrets.**

Apply the migrations:

```bash
dotnet ef database update --project Zayyen.Infrastructure --startup-project <API-project-folder>
```

Run:

```bash
dotnet run --project <API-project-folder> --launch-profile https
```

Swagger: `https://localhost:7231/swagger`

## Conventions

Responses share one shape:

```json
{
  "statusCode": 200,
  "success": true,
  "message": "Operation successful.",
  "data": {},
  "errors": []
}
```

- Protected endpoints expect `Authorization: Bearer <token>`.
- Uploaded images are stored in `wwwroot/uploads` and served from `/uploads/...`.
- The chat hub is at `/chatHub`.

