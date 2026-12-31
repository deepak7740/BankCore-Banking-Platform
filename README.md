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
| Cloud | AWS ECR |

## Architecture

```text
BankCore
├── src
│   ├── BankCore.Domain
│   ├── BankCore.Application
│   ├── BankCore.Infrastructure
│   ├── BankCore.Api
│   ├── BankCore.Web
│   └── BankCore.Worker
├── tests
│   └── BankCore.UnitTests
├── deployment
├── docs
│   └── architecture
└── BankCore.slnx
```

For the detailed system architecture, see [System Architecture](docs/architecture/system-architecture.md).

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server or LocalDB
- Docker Desktop (for containerization)

### Clone the repository

```bash
git clone https://github.com/deepak7740/BankCore-Banking-Platform.git
cd BankCore-Banking-Platform
```

### Build the solution

```bash
dotnet build BankCore.slnx
```

### Run unit tests

```bash
dotnet test tests/BankCore.UnitTests/BankCore.UnitTests.csproj
```

### Run the API

```bash
dotnet run --project src/BankCore.Api
```

Open `/swagger` using the API URL displayed in the console.

## Docker

Configure your local `.env` file with secure database and JWT credentials, then run:

```bash
docker compose up -d
```

Never commit `.env` or production secrets to GitHub.

## CI/CD Pipeline

Jenkins automates the following stages:

1. Checkout source code from GitHub.
2. Build the .NET solution in Release configuration.
3. Execute unit tests.
4. Verify Docker availability.
5. Build the Docker image.

The Docker image was successfully pushed to **AWS Elastic Container Registry (ECR)**.

AWS EC2 deployment was explored but is not currently running.

## Project Documentation

- [System Architecture](docs/architecture/system-architecture.md)

## Repository

[BankCore – GitHub](https://github.com/deepak7740/BankCore-Banking-Platform)
