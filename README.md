# Movie Shopper – Backend

A modern, production-ready movie search and shopping cart API built with **.NET 10**, **Clean Architecture**, and **Domain-Driven Design (DDD)**.

The system integrates external movie data (TMDB), supports advanced search capabilities, and provides secure authentication with OAuth2 and JWT.

---

## Features

### Movie Discovery
- Search movies by title with **debounced queries**
- Advanced filtering by:
  - Release year
  - Rating
  - Vote count
  - Genres
- **Database-first strategy** with fallback to external API (TMDB)
- Automatic **data enrichment and caching**

### Catalog Management
- Full movie catalog with:
  - Paging
  - Sorting
  - Editing
- **Optimistic concurrency** using ETags

### Favorites & Cart
- Add/remove favorites
- Persistent user-specific data
- Add movies to cart from favorites
- Designed for future checkout/payment flows

### Authentication & Security
- OAuth2 / OpenID Connect (Google login)
- JWT-based authentication
- Refresh token rotation
- Secure HTTP-only cookies
---

## Architecture

The system follows **Clean Architecture** with strong separation of concerns:

MB.Presentation → API (Controllers, Middleware)
MB.Application → Use Cases (CQRS, Services, DTOs)
MB.Domain → Core Business Logic (Entities, Value Objects)
MB.Infrastructure → Persistence & External Integrations

### Key Principles

- **Domain-Driven Design (DDD)**
  - Rich domain model with encapsulated business rules
- **CQRS (Command Query Responsibility Segregation)**
  - Separation of read and write operations
- **Dependency Inversion**
  - Domain is independent of frameworks and infrastructure
- **Strongly Typed IDs**
  ```csharp
  public readonly record struct MovieId;
  ```
Prevents primitive misuse and enforces correctness

### Domain Modeling
- Entities → Have identity (e.g. Movie, User)
- Value Objects → Immutable, no identity
- Strong typing eliminates primitive obsession
- Business rules enforced through domain methods (invariants)

### Tech Stack
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server (Azure SQL)
- Serilog + Application Insights
- FluentValidation
- Polly (resilience)
- Azure Key Vault

### Deployment
- The system is deployed in Azure:
- Azure App Service → Backend API
- Azure SQL Database → Data storage
- Azure Key Vault → Secrets management
- Application Insights → Logging & monitoring

### Configuration
- Local Development
- Configuration is loaded from:
```csharp
appsettings.Development.json
```

**Includes:**
- Database connection string
- TMDB API key
- JWT configuration
- Caching settings

**Production**
- All secrets are stored in Azure Key Vault
- No sensitive data is stored in source code

### Database Setup
**Prerequisites**
- SQL Server
- .NET 10 SDK

**Run Migrations**
```csharp
dotnet ef database update \
  --project src/MB.Infrastructure \
  --startup-project src/MB.Presentation
```

### Running the Application
cd src/MB.Presentation
dotnet run

The API will start locally on https://localhost:5173

### External Integrations
**TMDB API**
- Used for movie enrichment
- Data cached locally to reduce external calls
**Resilience**
- Retry policies
- Circuit breakers
- Controlled concurrency (SemaphoreSlim)

### Performance & Caching
- In-memory caching via IMemoryCache
- Configurable TTL
- Designed for future:
- Cache invalidation on updates/deletes
- Version-based consistency to prevent stale data

### Logging & Observability
- Structured logging using Serilog
- Integrated with Application Insights
- Request tracing and correlation IDs
- Custom telemetry for key flows

### Error Handling
- Global exception middleware
- Standardized responses using ProblemDetails (RFC 7807)
- Result pattern (Result<T>) instead of exceptions
- Clear error categorization (NotFound, Validation, etc.)

### Security
- JWT access tokens (short-lived)
- Refresh tokens (rotated + hashed)
- HTTP-only secure cookies
- OAuth2 external providers (Google)
- Secrets managed via Azure Key Vault

### Testing & Maintainability
- Clear layer boundaries enable unit testing
- Infrastructure isolated behind interfaces
- Domain logic fully testable without dependencies