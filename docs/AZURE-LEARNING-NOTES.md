# Azure learning notes

These notes distinguish what can be studied locally from what will require Azure later. They do not claim that Azure resources have been created.

## What runs locally today

- ASP.NET Core API and Worker
- SQL Server in Docker
- SQL-backed message store
- Mock connector
- OpenTelemetry console exporters in Development
- xUnit tests and GitHub Actions

A paid Azure account is not required for this shell.

## Azure Functions

Azure Functions supports .NET 10 through the isolated worker model. The in-process model is no longer the path for current .NET versions.

If a Functions host is added later:

- Use the isolated worker model
- Prefer Flex Consumption for Linux hosting of .NET 10
- Keep job and message contracts in Application so Functions remain a host, not the core design

This repository does not currently contain a Functions project.

## Azure Service Bus

Service Bus is the intended future broker for integration messages. The current `IMessageBus` interface exists so a Service Bus implementation can replace the local SQL store later.

No Service Bus namespace, queue or connection string is included. Do not commit cloud credentials.

## OpenTelemetry and Azure Monitor

The shell registers OpenTelemetry tracing and metrics. Development exports to the console. A later exercise can add an Azure Monitor exporter after the local signals are understood.

## Identity and secrets

Future Azure work should use managed identity and a secret store. Local SQL passwords in configuration are development conveniences only.

## Suggested Azure learning order

1. Understand the local job and message pipeline
2. Replace the SQL message store with Service Bus in an optional configuration
3. Add a Functions host for one trigger
4. Export telemetry to Azure Monitor
5. Attempt a real or sandbox Business Central or Dataverse connector
