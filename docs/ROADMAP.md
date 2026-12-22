# Roadmap

This roadmap describes intended learning increments. Items below the current shell are planned work, not completed features.

## Milestone 0 — Local architecture shell

Status: established as the starting point for the repository.

- Solution structure and project references
- Connector, message-processing and job-execution interfaces
- Mock product connector and canonical product pipeline
- Local SQL Server persistence and SQL-backed messaging
- API enqueue endpoints and Worker background processing
- Health checks, structured logging, configuration and OpenTelemetry console exporters
- Unit and integration tests
- Docker Compose and GitHub Actions

## Milestone 1 — Stronger local messaging

- Safer job and message claiming
- Basic retry behaviour
- Failed-message inspection

## Milestone 2 — REST connector

- A second connector that reads fictional product data over HTTP
- Configuration for local stub endpoints

## Milestone 3 — Scheduling and webhooks

- Scheduled synchronisation
- A local webhook receiver for inbound events

## Milestone 4 — Azure Service Bus experiment

- Optional Service Bus transport behind the existing message interface
- Local development remains possible without Azure

## Milestone 5 — Azure Functions host

- Isolated worker Functions for selected triggers
- Keep the core pipeline independent of the Functions host

## Milestone 6 — Business system connectors

- Business Central connector experiments
- Dataverse connector experiments
- Monitoring and recovery improvements

Each later milestone should add tests, update documentation and keep local development possible without paid Azure services.
