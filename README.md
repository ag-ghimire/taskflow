# 🌊 TaskFlow

![TaskFlow Hero](./taskflow_hero_1768714538080.png)

TaskFlow is a high-performance, **Modular Monolith** project management and collaboration platform built with **.NET 10**. It leverages **Domain-Driven Design (DDD)** principles and **.NET Aspire** for modern, cloud-native orchestration.

## 🚀 Overview

TaskFlow simplifies complex project management by providing an AI-enhanced experience for teams. It is designed to be scalable, maintainable, and easy to deploy, making it a robust foundation for modern enterprise applications.

---

## 🏗️ Architecture

TaskFlow is architected as a **Modular Monolith**, striking the perfect balance between the simplicity of a monolith and the scalability of microservices.

### Key Architectural Patterns
- **Modular Monolith**: Each domain (Users, Projects, Tasks, etc.) is isolated into its own module.
- **Domain-Driven Design (DDD)**: Strong focus on the core domain logic with clear boundaries (Aggregate Roots, Entities, Value Objects).
- **CQRS**: Command Query Responsibility Segregation using **MediatR** for clean separation of concerns.
- **In-Process Messaging**: Modules communicate via an event bus to maintain loose coupling.

### System Diagram

```mermaid
graph TD
    subgraph AppHost ["AppHost (.NET Aspire)"]
        API["TaskFlow.API"]
    end

    subgraph Modules ["Modules"]
        Users["Users Module"]
        Projects["Projects Module"]
        Tasks["Tasks Module"]
        AI["AI Module"]
        Reporting["Reporting Module"]
    end

    subgraph Infrastructure ["Infrastructure"]
        Persistence[("SQLite Persistence")]
        Messaging["In-Process Event Bus"]
    end

    API --> Users
    API --> Projects
    API --> Tasks
    API --> AI
    API --> Reporting

    Users -.-> Messaging
    Projects -.-> Messaging
    Tasks -.-> Messaging
    AI -.-> Messaging
    
    Messaging -.-> Reporting

    Users --> Persistence
    Projects --> Persistence
    Tasks --> Persistence
```

---

## 🛠️ Technology Stack

| Feature | Technology |
| :--- | :--- |
| **Framework** | .NET 10 |
| **Orchestration** | .NET Aspire |
| **Database** | SQLite (Entity Framework Core) |
| **Messaging** | MediatR (In-Process Event Bus) |
| **API** | ASP.NET Core Minimal APIs |
| **Documentation** | Swagger / OpenApi |
| **Testing** | xUnit, NetArchTest |

---

## 📂 Project Structure

- `AppHost/`: The .NET Aspire orchestration project.
- `src/TaskFlow.API/`: The main entry point for the API services.
- `src/Modules/`: Independent modules (Users, Projects, Tasks, AI, Reporting).
- `src/Infrastructure/`: Cross-cutting concerns like Persistence and Messaging.
- `src/TaskFlow.Shared/`: Common utilities and base classes for DDD.
- `tests/`: Unit, Integration, and Architecture tests.

---

## 🏃 Running Locally

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (Required for some Aspire components)
- An IDE (VS 2022, JetBrains Rider, or VS Code)

### Steps
1. **Clone the repository**:
   ```bash
   git clone https://github.com/your-username/sturdy-octo-spoon.git
   cd sturdy-octo-spoon
   ```

2. **Run via .NET Aspire**:
   The easiest way to run the whole system is through the `AppHost`:
   ```bash
   dotnet run --project AppHost/TaskFlow.AppHost.csproj
   ```

3. **Access the Dashboard**:
   Aspire will provide a URL to the **Aspire Dashboard** where you can see the health, logs, and endpoints of all services.

---

## 📜 License

Distributed under the MIT License. See `LICENSE` for more information.