# MovieBrowser

A movie search/buy shopping cart with OAuth2 authentication, built with .NET 10 and Sql Server.

The REST APIs and also the SQL Server are deployed to Azure

## Prerequisites

- .NET 10 SDK

## Database Setup

- MSSQL

### 2. Update Connection String

The default connection string in `appsettings.Development.json`:

### 3. Run Migrations

```bash
dotnet ef database update --project src/MB.Infrastructure --startup-project src/MB.Presentation
```

## Running the Application

```bash
cd src/MB.Presentation
dotnet run
```

## Features

- **Movie Search by Name**: Searches database first, falls back to TMDB API if not found
- **Movie Search by Filters**: Filter by date, rating, cast, genres
- **Automatic Database Caching**: Movies from TMDB API are saved to database for faster future searches
- **OAuth2 Authentication**: JWT-based authentication
- **Shopping Cart**: Add movies to cart with pricing

## Configuration

All configurations for deployed app will be fetched from keyvault.
Locally it is fetched from `appsettings.Development.json`

See `appsettings.Development.json` for:
- Database connection string
- TMDB API credentials
- JWT secret and settings
- Caching configuration