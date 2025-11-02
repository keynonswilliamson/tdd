# Ordering System - TDD Project

A full-fledged ordering system built with ASP.NET Core Razor Pages, following **Clean Architecture** principles and **Test-Driven Development (TDD)** practices.

## Features

- 🏗️ **Clean Architecture** - Properly separated into Domain, Application, Infrastructure, and Presentation layers
- ✅ **TDD Approach** - Comprehensive test coverage using both MSTest and xUnit
- 🔄 **Dependency Injection** - Extensively used throughout the application and tests
- 📝 **CRUD Operations** - Full Create, Read, Update, Delete functionality for:
  - Customers
  - Orders
  - Customer Service Records
- 🎯 **Async Operations** - All service calls are asynchronous for better performance
- 🧪 **Testing Frameworks**:
  - MSTest with Moq and FluentAssertions
  - xUnit with Moq and FluentAssertions
- 💾 **Fake Data** - In-memory repositories (no database required for development)

## Architecture

```
tdd/
├── Domain/                  # Core business entities
│   ├── Customer.cs
│   ├── Order.cs
│   └── CustomerServiceRecord.cs
├── Application/             # Business logic and interfaces
│   ├── Interfaces/         # Repository interfaces
│   └── Services/           # Application services
├── Infrastructure/          # Data access implementations
│   └── Repositories/        # Fake repositories (in-memory)
├── Pages/                   # Razor Pages (Presentation layer)
│   ├── Customers/
│   ├── Orders/
│   └── CustomerServiceRecords/
└── tdd.Tests.*/            # Test projects
```

## Getting Started

### Prerequisites

- .NET 9.0 SDK or later
- Visual Studio 2022 or VS Code (or any .NET IDE)

### Running the Application

1. Navigate to the project directory:
   ```bash
   cd tdd/tdd
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

4. Open your browser to `https://localhost:5001` (or the port shown in the console)

### Running Tests

Run all tests:
```bash
dotnet test
```

Run only MSTest:
```bash
dotnet test --filter TestCategory=MSTest
```

Run only xUnit:
```bash
dotnet test --filter TestCategory=xUnit
```

## Technology Stack

- **Framework**: ASP.NET Core 9.0
- **UI**: Razor Pages
- **Testing**:
  - MSTest
  - xUnit
  - Moq (mocking framework)
  - FluentAssertions (fluent assertions)

## Project Structure

### Domain Layer
Contains the core business entities (`Customer`, `Order`, `CustomerServiceRecord`) with no dependencies on other layers.

### Application Layer
- **Interfaces**: Define contracts for data access (`ICustomerRepository`, `IOrderRepository`, etc.)
- **Services**: Implement business logic (`CustomerService`, `OrderService`, etc.)

### Infrastructure Layer
- **Repositories**: Fake in-memory implementations of repository interfaces
- Ready to be replaced with real database implementations (EF Core, Dapper, etc.)

### Presentation Layer
- **Razor Pages**: All CRUD pages for Customers, Orders, and Customer Service Records
- Follows Clean Architecture - depends only on Application layer

## Dependency Injection

All dependencies are configured in `Program.cs` using ASP.NET Core's built-in DI container:

- Repositories are registered as `Scoped` lifetime
- Services are registered as `Scoped` lifetime
- All dependencies use interfaces for easy swapping and testing

## Testing

Tests use dependency injection extensively:
- Mocks are created using **Moq**
- Assertions use **FluentAssertions** for readable test code
- Tests are isolated - each test sets up its own mocks
- Both MSTest and xUnit examples are provided

## Future Enhancements

- Add real database support (EF Core)
- Add authentication and authorization
- Add API endpoints
- Add more comprehensive validation
- Add pagination for large datasets
- Add search and filtering

## License

This project is for educational purposes.

