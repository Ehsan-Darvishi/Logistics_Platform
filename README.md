# Logistics Platform API

A production-style backend for on-demand delivery logistics, inspired by platforms such as **AloPeyk**, **SnappBox**, **Uber Delivery**, and **DoorDash**. Customers create delivery orders, the system dispatches the nearest available courier, and all parties track order progress in real time.

## Project Overview

This solution models the core delivery workflow:

1. A **customer** creates a delivery order with pickup and drop-off coordinates.
2. The **dispatch engine** finds available couriers and assigns the nearest one (Haversine distance).
3. The **courier** accepts the order, picks up the package, and delivers it.
4. **Customers** follow status changes via REST and SignalR in real time.

The codebase is structured as a **Clean Architecture** portfolio project with clear layer boundaries, testable services, and production-oriented cross-cutting concerns (JWT auth, validation, logging, global exception handling).

## Architecture

```mermaid
flowchart TB
    subgraph Presentation["Presentation (Logistics.API)"]
        Controllers
        SignalR[OrderHub]
        Middleware[Exception Middleware]
        Swagger
    end

    subgraph Application["Application (Logistics.Application)"]
        Services[Application Services]
        DTOs
        Validators[FluentValidation]
        Result[Result Pattern]
    end

    subgraph Domain["Domain (Logistics.Domain)"]
        Entities
        Enums
        Rules[Domain Rules]
        Interfaces[Repository Contracts]
    end

    subgraph Infrastructure["Infrastructure (Logistics.Infrastructure)"]
        EF[EF Core + PostgreSQL]
        Identity[ASP.NET Identity + JWT]
        Repos[Repositories]
        Distance[Haversine Service]
        SignalRNotify[SignalR Notifications]
    end

    Controllers --> Services
    SignalR --> SignalRNotify
    Services --> Domain
    Services --> Interfaces
    Repos --> EF
    Identity --> EF
    Distance --> Services
    SignalRNotify --> SignalR
```

### Layer Responsibilities

| Layer | Responsibility |
|-------|----------------|
| **Domain** | Entities, enums, state transitions, repository contracts — no external dependencies |
| **Application** | Use cases, DTOs, validation, `Result<T>` responses, service orchestration |
| **Infrastructure** | EF Core, Identity/JWT, repositories, distance calculation, SignalR notifications |
| **API** | HTTP endpoints, Swagger, middleware, hub mapping, DI composition root |

### Key Architectural Decisions

- **Clean Architecture dependency rule**: Domain has zero infrastructure references; Application depends only on Domain; Infrastructure implements Application/Domain abstractions.
- **Result pattern**: Services return `Result<T>` instead of throwing for expected failures (not found, validation, business rules).
- **Repository + Unit of Work**: Generic repository with specialized `OrderRepository` for eager-loaded tracking data.
- **Domain-driven transitions**: `Order.TransitionTo()` enforces valid status changes in the domain layer.
- **Auto-dispatch on create**: Order creation triggers nearest-courier assignment; manual re-dispatch is also exposed.
- **SignalR groups**: Clients join `order-{orderId}` groups to receive `OrderAssigned`, `OrderAccepted`, `OrderPickedUp`, and `OrderDelivered` events.

## Features

### Authentication
- Register / Login
- JWT token generation
- Role-based authorization (`Admin`, `Customer`, `Courier`)

### Customers
- Create, get by ID, list customers

### Couriers
- Create courier, update GPS location, change status, get by ID, list couriers

### Orders
- Create order (auto-dispatch), get by ID, list orders, cancel order
- Courier workflow: accept → pick up → deliver

### Dispatching
- Assign nearest available courier using Haversine distance

### Tracking
- Current order status
- Full order status timeline

### Real-Time
- SignalR `OrderHub` at `/hubs/orders`

## Technologies

- ASP.NET Core 9 Web API
- Entity Framework Core 9 + PostgreSQL
- ASP.NET Core Identity + JWT Bearer
- SignalR
- Swagger / OpenAPI (XML comments)
- FluentValidation
- Serilog
- xUnit, Moq, FluentAssertions
- Docker & Docker Compose

## Project Structure

```
LogisticsPlatform/
├── src/
│   ├── Logistics.API/           # Controllers, middleware, Program.cs
│   ├── Logistics.Application/   # Services, DTOs, validators
│   ├── Logistics.Domain/        # Entities, enums, interfaces
│   └── Logistics.Infrastructure/# EF Core, Identity, repositories
├── tests/
│   └── Logistics.UnitTests/
├── Dockerfile
├── docker-compose.yml
└── LogisticsPlatform.sln
```

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL 16+](https://www.postgresql.org/) (or use Docker Compose)
- [Docker](https://www.docker.com/) (optional)

## Setup Instructions

### 1. Clone and restore

```bash
git clone <repository-url>
cd LogisticsPlatform
dotnet restore
```

### 2. Configure PostgreSQL

Update the connection string in `src/Logistics.API/appsettings.json` if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=logistics_db;Username=postgres;Password=postgres"
}
```

### 3. Apply migrations

Migrations run automatically on startup. To apply manually:

```bash
dotnet ef database update --project src/Logistics.Infrastructure --startup-project src/Logistics.API
```

### 4. Run the API

```bash
dotnet run --project src/Logistics.API
```

Swagger UI: [http://localhost:5000](http://localhost:5000) (or the port in `launchSettings.json`)

### 5. Default admin account

| Field | Value |
|-------|-------|
| Email | `admin@logistics.local` |
| Password | `Admin@12345` |
| Role | `Admin` |

## Docker Instructions

```bash
docker compose up --build
```

| Service | URL |
|---------|-----|
| API | http://localhost:8080 |
| Swagger | http://localhost:8080 |
| PostgreSQL | localhost:5432 |

Stop services:

```bash
docker compose down
```

## API Documentation

All endpoints return a consistent envelope:

```json
{
  "success": true,
  "data": { },
  "error": null,
  "errorCode": null
}
```

### Authentication

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | None | Register user |
| POST | `/api/auth/login` | None | Login and receive JWT |

### Customers

| Method | Endpoint | Roles |
|--------|----------|-------|
| POST | `/api/customers` | Admin |
| GET | `/api/customers/{id}` | Admin, Customer |
| GET | `/api/customers` | Admin |

### Couriers

| Method | Endpoint | Roles |
|--------|----------|-------|
| POST | `/api/couriers` | Admin |
| PUT | `/api/couriers/{id}/location` | Admin, Courier |
| PUT | `/api/couriers/{id}/status` | Admin, Courier |
| GET | `/api/couriers/{id}` | Authenticated |
| GET | `/api/couriers` | Admin |

### Orders

| Method | Endpoint | Roles |
|--------|----------|-------|
| POST | `/api/orders` | Admin, Customer |
| GET | `/api/orders/{id}` | Authenticated |
| GET | `/api/orders` | Admin |
| POST | `/api/orders/{id}/cancel` | Admin, Customer |
| POST | `/api/orders/{orderId}/accept?courierId=` | Admin, Courier |
| POST | `/api/orders/{orderId}/pickup?courierId=` | Admin, Courier |
| POST | `/api/orders/{orderId}/deliver?courierId=` | Admin, Courier |

### Dispatch

| Method | Endpoint | Roles |
|--------|----------|-------|
| POST | `/api/dispatch/assign/{orderId}` | Admin, Customer |

### Tracking

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/tracking/{orderId}/status` | Authenticated |
| GET | `/api/tracking/{orderId}/timeline` | Authenticated |

### SignalR Hub

- **URL**: `/hubs/orders?access_token={jwt}`
- **Methods**: `JoinOrderGroup(orderId)`, `LeaveOrderGroup(orderId)`
- **Events**: `OrderAssigned`, `OrderAccepted`, `OrderPickedUp`, `OrderDelivered`

## Running Tests

```bash
dotnet test
```

Tests cover:

- Haversine distance calculation
- Order creation
- Nearest-courier assignment
- Order status transitions

## Future Improvements

- **Geospatial indexing** with PostGIS for scalable courier search
- **Redis pub/sub** for horizontal SignalR scale-out
- **CQRS + MediatR** for larger command/query separation
- **Outbox pattern** for reliable domain events
- **Rate limiting** and API versioning
- **Courier mobile SDK** with background location streaming
- **Pricing engine** with surge pricing and vehicle types
- **Kubernetes manifests** and health check dashboards
- **Integration tests** with Testcontainers for PostgreSQL

## License

MIT — suitable for portfolio and learning purposes.
