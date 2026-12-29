# BankCore – Enterprise Banking Transaction Platform

A secure banking backend application built using **ASP.NET Core Web API, .NET 10, SQL Server and Docker**, following Clean Architecture principles.

## Features

- Customer and bank account management.
- Deposits, withdrawals and fund transfers.
- Double-entry ledger management.
- Transaction history and account statements.
- PDF statement generation.
- JWT authentication and role-based authorization.
- Global exception handling and Serilog logging.
- FluentValidation and API rate limiting.

## Technology Stack

| Category | Technologies |
|---|---|
| Backend | C#, ASP.NET Core Web API, .NET 10 |
| Database | SQL Server, Entity Framework Core |
| Security | ASP.NET Core Identity, JWT |
| Validation & Logging | FluentValidation, Serilog |
| PDF | QuestPDF |
| Testing | xUnit, Moq |
| DevOps | Docker, Docker Compose, Jenkins |
| Version Control | Git, GitHub |

## Architecture

```text
BankCore
├── BankCore.Domain
├── BankCore.Application
├── BankCore.Infrastructure
├── BankCore.Api
├── BankCore.Web
├── BankCore.Worker
└── BankCore.UnitTests
```

## Getting Started

**Prerequisites:** .NET 10 SDK, SQL Server or LocalDB, Docker Desktop.

Clone the repository:

```bash
git clone https://github.com/deepak7740/BankCore-Banking-Platform.git
cd BankCore-Banking-Platform
```

Build the solution:

```bash
dotnet build BankCore.slnx
```

Run unit tests:

```bash
dotnet test tests/BankCore.UnitTests/BankCore.UnitTests.csproj
```

Run the API:

```bash
dotnet run --project src/BankCore.Api
```

Open `/swagger` using the API URL displayed in the console.

## Docker

Configure your local `.env` file with secure database and JWT credentials, then run:

```bash
docker compose up -d
```

## CI/CD

Jenkins pipeline automates:

1. GitHub source checkout.
2. .NET Release build.
3. Unit test execution.
4. Docker CLI verification.
5. Docker image creation.

## Future Enhancements

- AWS ECR and EC2 deployment.
- AWS RDS database hosting.
- AWS S3 document storage.
- AWS CloudWatch monitoring.

## Git