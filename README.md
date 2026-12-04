# SmartQueue API

**SmartQueue API** is a queue management RESTful web service built with **.NET 10**, **Entity Framework Core**, and **SQL Server**, structured around **Clean Architecture** principles. It manages customer queue entries safely under concurrent requests using SQL Server pessimistic row-level locking (`UPDLOCK`, `ROWLOCK`, `READPAST`).

## Architecture

The solution is organized into four decoupled layers:

- **Domain** — Core entities, enums, and domain abstractions with zero external dependencies.
- **Application** — Use cases, DTOs, service interfaces, and business logic orchestration.
- **Infrastructure** — EF Core `DbContext`, database migrations, repository implementations with concurrency-safe locking, and dependency injection setup.
- **Api** — ASP.NET Core Web API controllers, Swagger/OpenAPI configuration, and application entry point.

## Tech Stack

- **.NET 10** (ASP.NET Core Web API)
- **Entity Framework Core 10**
- **Microsoft SQL Server**
- **Swashbuckle (Swagger / OpenAPI 3.0)**

## API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `POST` | `/api/Queue` | Adds a new customer to the queue (`EnqueueCustomerRequest`). |
| `GET` | `/api/Queue` | Retrieves all active items currently in the queue. |
| `GET` | `/api/Queue/{id}` | Retrieves details of a specific queue entry by ID. |
| `POST` | `/api/Queue/next` | Dequeues and serves the next waiting customer safely under concurrency. |
| `DELETE` | `/api/Queue/{id}` | Removes or cancels a queue entry by ID. |

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or Developer Edition)

### Setup & Run

1. **Clone the repository**
   ```bash
   git clone [https://github.com/](https://github.com/)<your-username>/SmartQueue.git
   cd SmartQueue
