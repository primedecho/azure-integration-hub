# Architecture

This document describes the intended structure of the learning solution. It reflects the initial local shell, not a completed integration platform.

## Goals

- Keep connector, job and message contracts independent of any one host
- Make local development possible without Azure
- Leave room for Service Bus, Functions and real business-system connectors later

## Projects

### Integration.Domain

Contains canonical products, integration jobs, integration messages and domain rules.

### Integration.Application

Contains use cases and contracts for connectors, jobs, messages and product queries.

### Integration.Connectors

Implements `IExternalSystemConnector`. The current connector returns fictional product data.

### Integration.Infrastructure

Implements EF Core persistence, the local SQL message store, background workers and OpenTelemetry registration.

### Integration.Api

ASP.NET Core composition root for health checks, connector listing, job enqueueing and product reads.

### Integration.Worker

Background host that claims pending jobs and messages. It also exposes health checks.

## Local message flow

1. The API creates a pending `product-sync` job.
2. The Worker claims the job and asks the selected connector for products.
3. The job executor publishes one `product.imported` message per product.
4. The Worker receives each message and runs the matching processor.
5. The processor upserts a canonical product keyed by source system and SKU.

The API and Worker share the same SQL Server database. The local message store is a SQL table, not Azure Service Bus.

## Local versus future Azure pieces

| Concern | Local demonstration | Future Azure option |
| --- | --- | --- |
| Messaging | SQL `IntegrationMessages` table | Azure Service Bus |
| Hosting jobs | Worker background services | Azure Functions isolated worker |
| Telemetry | Console exporters in Development | Azure Monitor or another exporter |
| Source systems | Mock connector | REST, Business Central, Dataverse |

## Testing approach

- Unit tests cover domain rules, job transitions and the mock connector
- Integration tests host the API in the Testing environment, process a mock sync and read the imported products

## What is deliberately unfinished

Retries, dead-letter handling, competing-consumer safety, webhooks and Azure transports should be added behind the existing interfaces rather than by putting integration logic into controllers.
