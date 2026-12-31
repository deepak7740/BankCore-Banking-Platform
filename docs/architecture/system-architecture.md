

flowchart TB

&#x20;   U\["User / Client"]

&#x20;   WEB\["BankCore Web - ASP.NET Core MVC"]

&#x20;   API\["BankCore API - ASP.NET Core Web API"]



&#x20;   subgraph APP\["Application Layer"]

&#x20;       S\["Services"]

&#x20;       I\["Interfaces"]

&#x20;       V\["Business Use Cases"]

&#x20;   end



&#x20;   subgraph CORE\["Domain Layer"]

&#x20;       E\["Customer"]

&#x20;       A\["BankAccount"]

&#x20;       T\["Transaction"]

&#x20;       L\["LedgerEntry"]

&#x20;   end



&#x20;   subgraph INFRA\["Infrastructure Layer"]

&#x20;       R\["Repositories"]

&#x20;       EF\["Entity Framework Core"]

&#x20;       PDF\["QuestPDF"]

&#x20;       DB\[("SQL Server - BankCoreDB")]

&#x20;   end



&#x20;   U --> WEB

&#x20;   WEB -->|"HTTP / REST"| API

&#x20;   API --> S

&#x20;   S --> I

&#x20;   S --> V

&#x20;   S --> CORE

&#x20;   I --> R

&#x20;   R --> EF

&#x20;   EF --> DB

&#x20;   PDF --> API



&#x20;   subgraph DEVOPS\["DevOps Pipeline"]

&#x20;       GH\["GitHub Repository"]

&#x20;       J\["Jenkins CI"]

&#x20;       TEST\["Build \& Unit Tests"]

&#x20;       D\["Docker Image"]

&#x20;       ECR\["AWS ECR"]

&#x20;       EC2\["AWS EC2 - Deployment Target"]

&#x20;       GH --> J

&#x20;       J --> TEST

&#x20;       TEST --> D

&#x20;       D --> ECR

&#x20;       ECR -.->|"Planned deployment"| EC2

&#x20;   end



