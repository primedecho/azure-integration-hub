# Azure Integration Hub

A personal learning project focused on enterprise system integrations, middleware, distributed systems and Microsoft Azure development.

The long-term objective is to gradually build an integration platform that can exchange information between independent business applications, such as ERP systems, CRM platforms, e-commerce platforms and external supplier APIs.

This repository is being developed gradually as a personal learning exercise, with AI assistance where useful. The focus is on understanding integration architecture rather than generating a finished enterprise product.

## Project overview

The current solution is a local integration shell. It demonstrates how a mock connector can retrieve fictional product data and pass that data through a job, message and persistence pipeline.

Local demonstrations and future Azure integrations are separate:

- **Local demonstration:** SQL Server, an in-process or SQL-backed message store, a mock connector, ASP.NET Core hosts and console OpenTelemetry exporters
- **Future Azure integrations:** Azure Functions, Azure Service Bus, Azure Monitor and real business-system connectors

The local project does not provision Azure resources and does not require a paid Azure account.

## Motivation and learning objectives

This project is a structured way to practise:

- Asynchronous programming
- Dependency injection
- Interfaces and abstractions
- Distributed systems
- Event-driven architecture
- Message queues
- API integration patterns
- Resilience and retry policies
- Idempotency
- Observability
- Azure cloud services
- Containerisation
- CI/CD

See [docs/AZURE-LEARNING-NOTES.md](docs/AZURE-LEARNING-NOTES.md) and [docs/INTEGRATION-PATTERNS.md](docs/INTEGRATION-PATTERNS.md).

## Current development status

The repository contains a runnable local architecture with:

- Domain, Application, Infrastructure, Connectors, API and Worker projects
- Interfaces for external connectors, message processing and job execution
- A mock product connector that returns fictional catalogue data
- A product-sync job that publishes messages for later processing
- SQL Server persistence for jobs, messages and canonical products
- A local SQL message store used instead of Azure Service Bus
- Health-check endpoints, structured logging, configuration and dependency injection
- OpenTelemetry tracing and metrics with console exporters in Development
- Unit and integration tests
- Docker Compose for local SQL Server
- A GitHub Actions workflow that restores, builds and tests the solution

The following are not implemented yet: real REST connectors, webhooks, Azure Service Bus, Azure Functions hosts, retry policies, dead-letter handling, Business Central connectors and Dataverse connectors.

## Enterprise integration concepts

The shell explores a simplified integration flow:

1. An external system connector reads source data
2. An integration job coordinates the synchronisation
3. Messages carry imported records through a processing pipeline
4. A processor transforms source records into a canonical product model
5. The API exposes jobs, connectors and stored products for inspection

More detail is in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Technology stack

- C# and .NET 10 LTS
- ASP.NET Core
- Azure Functions, planned and documented; not hosted in this shell
- Azure Service Bus, planned; local SQL messaging is used now
- Background services
- Entity Framework Core
- SQL Server
- OpenTelemetry
- Docker
- GitHub Actions
- xUnit

Azure Functions supports .NET 10 through the isolated worker model. That host will be added later. Linux Consumption is not a supported plan for .NET 10 Functions; Flex Consumption is the documented Linux option. See [docs/DECISIONS.md](docs/DECISIONS.md).

## Architecture and message flow

- `Integration.Domain` holds canonical products, jobs and messages
- `Integration.Application` holds connector, messaging and job contracts
- `Integration.Connectors` contains the mock product connector
- `Integration.Infrastructure` implements EF Core, local messaging and background processing
- `Integration.Api` accepts job requests and exposes read endpoints
- `Integration.Worker` polls pending jobs and messages

Local product-sync flow:

1. `POST /api/jobs/product-sync` creates a pending job
2. The Worker claims the job and calls the mock connector
3. Each fictional product is published as a `product.imported` message
4. The Worker processes the message and upserts a canonical product
5. `GET /api/products` returns the stored catalogue

## Planned features

- REST API connectors
- Scheduled synchronisation
- Webhook processing
- Message queues
- Background jobs
- Retry policies
- Dead-letter processing
- Idempotency
- Data transformation
- Integration monitoring
- Error handling and recovery
- Azure Functions integration
- Azure Service Bus integration
- Business Central and Dataverse connectors

## Local development instructions

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Docker, for SQL Server

### Start SQL Server

```powershell
docker compose up -d
```

Compose publishes SQL Server 2022 on host port `14335` with the local development password `Your_password123`. That password is for local learning only. Port `14335` keeps this project beside other local SQL Server instances.

### Restore, build and test

```powershell
dotnet restore AzureIntegrationHub.slnx
dotnet build AzureIntegrationHub.slnx
dotnet test AzureIntegrationHub.slnx
```

Integration tests use an in-memory database and message bus. Local API and Worker use still expect SQL Server.

### Run the API

```powershell
dotnet run --project src/Integration.Api --launch-profile http
```

Useful endpoints:

- Health: [http://localhost:5201/health](http://localhost:5201/health)
- Connectors: [http://localhost:5201/api/connectors](http://localhost:5201/api/connectors)
- Start a mock sync: `POST http://localhost:5201/api/jobs/product-sync`
- Jobs: [http://localhost:5201/api/jobs](http://localhost:5201/api/jobs)
- Products: [http://localhost:5201/api/products](http://localhost:5201/api/products)

In Development, the API applies migrations when SQL Server is available. The API enqueues jobs and does not process them itself.

### Run the Worker

In a second terminal:

```powershell
dotnet run --project src/Integration.Worker --launch-profile http
```

Worker health: [http://localhost:5202/health](http://localhost:5202/health)

The Worker must be running for a queued product-sync job to complete.

## Optional Azure deployment plans

No Azure resources are created by this repository. Later learning work may add:

- An Azure Functions isolated worker host for selected integration triggers
- Azure Service Bus queues as a replacement for the local SQL message store
- Azure Monitor or another OpenTelemetry exporter instead of the Development console exporter
- Managed identity and Key Vault for secrets

Those steps should happen only after the local pipeline is understood, and they should use a personal Azure subscription chosen by the repository owner.

## Known limitations

- This is a learning shell, not a production integration platform
- Only a mock product connector is implemented
- Local messaging uses SQL Server rather than Azure Service Bus
- Azure Functions, webhooks, retries, dead-letter queues and real ERP or CRM connectors are not implemented
- Job and message claiming is intentionally simple and is not safe for competing consumers
- OpenTelemetry is exported to the console in Development only
- Local SQL Server credentials are development conveniences and are not suitable for shared environments
- Dockerfiles are a starting point; container orchestration for the API and Worker is not finished
- The project is not production-ready and is not offered as a supported product

## Sharing and reuse

This repository is public for learning, experimentation and knowledge sharing. Feel free to use, copy, modify or redistribute my original code for any purpose. It is provided as-is, without warranty or support. Third-party dependencies retain their respective licenses.
