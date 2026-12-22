# Decisions

This log records foundational choices for the learning project.

## 2026-12-22 — Build a local integration shell first

The first milestone is a local pipeline with a mock connector. Paid Azure infrastructure is not provisioned and is not required to run the project.

## 2026-12-22 — Use .NET 10 LTS

The solution targets .NET 10. Package versions are pinned to mutually compatible .NET 10 releases.

## 2026-12-22 — Keep Azure Functions out of the initial host set

Azure Functions supports .NET 10 through the isolated worker model. The initial solution uses an ASP.NET Core Worker so the pipeline can run locally without Functions tooling or an Azure subscription. A Functions host is planned later. Linux Consumption is not supported for .NET 10 Functions; Flex Consumption is the documented Linux option.

## 2026-12-22 — Use SQL Server messaging locally instead of Azure Service Bus

`IMessageBus` is the messaging boundary. Local development stores messages in SQL Server so the project can run without a Service Bus namespace or connection string. Azure Service Bus remains a later optional transport.

## 2026-12-22 — Use SQL Server on host port 14335

Docker Compose publishes SQL Server on 14335 so this project can run beside other local SQL Server instances, including listeners on 1433, 14333 and 14334.

## 2026-12-22 — Retry database initialisation on startup

The API and Worker may start together and contend while SQL Server creates the database. Initialisation retries a few times before continuing in a degraded state.

## 2026-12-22 — Keep the API and Worker as separate hosts

The API accepts work and exposes read endpoints. The Worker claims jobs and messages. This split is closer to a real integration platform than processing everything inside the API.

## 2026-12-22 — Export OpenTelemetry to the console in Development

Console exporters are enough for local learning. Azure Monitor export is deferred.

## 2026-12-22 — Do not add a separate license file

The README states that original code may be used freely and that the repository is provided as-is. Third-party packages keep their own licenses.
