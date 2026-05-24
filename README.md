# ASP.NET Core REST API Boilerplate

A clean, production-ready REST API template built with ASP.NET Core 8, Entity Framework Core, and SQL Server. Follows repository/service pattern with full unit test coverage.

## Features

- **Clean architecture** — Controllers → Services → Repositories → DbContext
- **Dependency Injection** throughout
- **Entity Framework Core** with SQL Server
- **Dapper** support for complex queries
- **xUnit + Moq** test suite
- **Swagger UI** for local development
- **CORS** configured for Angular frontend (port 4200)

## Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | SQL Server |
| Testing | xUnit, Moq |
| Docs | Swagger / OpenAPI |

## Getting Started

```bash
# Clone
git clone https://github.com/tamunoharry/aspnet-api-boilerplate.git
cd aspnet-api-boilerplate

# Update connection string in appsettings.json
# "DefaultConnection": "Server=localhost;Database=AppDb;Trusted_Connection=True;"

# Apply migrations
dotnet ef database update

# Run
dotnet run
```

API will be available at `https://localhost:7001`. Swagger UI at `/swagger`.

## Endpoints

```
GET    /api/users        - List all users
GET    /api/users/{id}   - Get user by ID
POST   /api/users        - Create user
PUT    /api/users/{id}   - Update user
DELETE /api/users/{id}   - Delete user
```

## Running Tests

```bash
dotnet test
```

## Project Structure

```
├── Controllers/
│   └── UsersController.cs
├── Services/
│   └── UserService.cs
├── Repositories/
│   └── UserRepository.cs
├── Models/
│   └── User.cs
├── Data/
│   └── AppDbContext.cs
└── Tests/
    └── UserServiceTests.cs
```

## License

MIT
