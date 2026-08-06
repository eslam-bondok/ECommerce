# ECommerce Web API

## 📖 Project Overview
This project is a robust, scalable E-Commerce RESTful Web API designed to power modern online digital storefronts. It manages core e-commerce operations, including product catalog management, shopping cart state, secure order processing, and customer workflows. Developed with enterprise-grade standards, this API demonstrates proficiency in clean code, scalable system design, and maintainable .NET back-end architecture.

---

## 🏛 Architecture Overview

The solution strictly enforces separation of concerns and layer independence using **Clean Architecture**:

```text
                  ┌──────────────────────────────────┐
                  │          ECommerce (API)         │
                  └────────────────┬─────────────────┘
                                   │
                  ┌────────────────▼─────────────────┐
                  │       ECommerce.Application      │
                  └────────────────┬─────────────────┘
                                   │
                  ┌────────────────▼─────────────────┐
                  │         ECommerce.Domain         │
                  └────────────────▲─────────────────┘
                                   │
                  ┌────────────────┴─────────────────┘
                  │     ECommerce.Infrastructure     │
                  └──────────────────────────────────┘
```

* **API Layer (`ECommerce`)**: Handles HTTP requests, Controllers, JWT Authentication, and Global Exception Handling.
* **Application Layer (`ECommerce.Application`)**: Encapsulates use cases, MediatR Handlers, FluentValidation rules, AutoMapper profiles, and Redis cache abstractions.
* **Domain Layer (`ECommerce.Domain`)**: Contains enterprise core logic, Domain Entities, Repository interfaces, Domain Errors (`OrderErrors`), and `Result<T>` pattern wrappers.
* **Infrastructure Layer (`ECommerce.Infrastructure`)**: Manages `AppDbContext`, EF Core mappings, Repository implementations, Redis services, and EF Interceptors (e.g., Soft Delete).

---

## 🛠 Tech Stack & Tools

* **Framework:** .NET 8 / .NET Core
* **Architecture:** Clean Architecture, CQRS Pattern, SOLID Principles
* **Messaging:** MediatR (Command / Query dispatcher)
* **Data Access:** Entity Framework Core
* **Caching:** Redis (Shopping Cart & Query Performance)
* **Validation:** FluentValidation pipeline behaviors
* **Mapping:** AutoMapper
* **Security:** JWT (JSON Web Tokens) Authentication & Authorization
* **Error Handling:** Global Exception Middleware

---

## 📂 Project Structure

```text
ECommerce/
├── ECommerce/                        # Presentation / API Layer
│   ├── Controllers/                 # REST Endpoints
│   ├── Middlewares/                 # Global Exception Handling
│   └── Program.cs                   # Dependency Injection & Middleware Pipeline
├── ECommerce.Application/            # Application Layer
│   ├── Features/                    # Vertical Slice Feature Modules (Orders, Products, etc.)
│   │   └── Orders/
│   │       ├── Commands/
│   │       └── Queries/             # e.g., GetOrderQuery & Handler
│   ├── Common/                      # Validation Behaviors & Mappings
│   └── Services/                    # Redis Cache Abstractions
├── ECommerce.Domain/                 # Domain Layer
│   ├── Entities/                    # Domain Models (Order, Customer, Product)
│   ├── DomainErrors/                # Standardized Error Definitions
│   ├── IRepositories/               # Repository Interfaces
│   └── Shared/                      # Result<T> Wrappers
└── ECommerce.Infrastructure/         # Infrastructure Layer
    ├── Persistence/                 # AppDbContext & Entity Configurations
    ├── Repositories/                # Repository Implementations
    ├── Services/                    # Redis Cache Services
    └── Interceptors/                # EF Core Interceptors (Soft Delete)
```

---

## 🚀 Key Features

- **CQRS via MediatR:** Clear separation between read queries and write commands for maximum scalability.
- **Result Pattern:** Unified `Result<T>` wrapper eliminating exception-driven flow control for business errors.
- **Pipeline Validation:** Automatic request payload validation prior to handling business logic.
- **Redis Integration:** Fast state management for shopping carts and high-read data caching.
- **Soft Delete Interceptor:** Automatic filtering and soft deletion at the EF Core level.

---

## ⚙️ Getting Started

### Prerequisites

* [.NET 8 SDK](https://dotnet.microsoft.com/download)
* SQL Server or PostgreSQL
* Redis Server (Local or Docker Container)

### Setup & Execution

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/your-username/ECommerce.git](https://github.com/your-username/ECommerce.git)
   cd ECommerce
   ```

2. **Configure Settings (`appsettings.json`):**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;",
       "Redis": "localhost:6379"
     },
     "Jwt": {
       "Secret": "YourSuperSecretKeyHere...",
       "Issuer": "ECommerceApi",
       "Audience": "ECommerceApiClients"
     }
   }
   ```

3. **Apply Database Migrations:**
   ```bash
   dotnet ef database update --project ECommerce.Infrastructure --startup-project ECommerce
   ```

4. **Run the Application:**
   ```bash
   dotnet run --project ECommerce
   ```

5. **Explore OpenAPI/Swagger:**
   Navigate to `https://localhost:7001/swagger` to inspect available endpoints.

---

## 🧪 Testing

Run tests across the solution to ensure stability:
```bash
dotnet test
```
