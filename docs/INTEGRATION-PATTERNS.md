# Integration patterns

These notes describe the patterns this project will explore. Only the mock product pipeline exists in code today.

## Connector

A connector isolates an external system behind a small interface. The mock product connector returns fictional catalogue data so the rest of the pipeline can be studied without a real supplier API.

## Canonical model

Source records are transformed into a canonical product with SKU, name, price, currency and source system. Later connectors should map into this model rather than leaking source-specific shapes through the hub.

## Job execution

A job represents one synchronisation request. The API accepts the request, the Worker executes it, and the job record stores status and outcome.

## Message processing

Imported products travel as messages. This separates retrieval from persistence and leaves room for queues, retries and dead-letter handling later.

## Idempotency

Messages carry an idempotency key derived from the job, source system and SKU. Products are upserted by source system and SKU so a repeated sync can refresh the catalogue without creating duplicate rows.

## Local queue substitute

Until Azure Service Bus is introduced, pending messages are stored in SQL Server. This is a learning substitute, not a claim that SQL Server is the intended production broker.

## Observability

Correlation identifiers travel with jobs and messages. OpenTelemetry tracing and metrics are registered so later work can add richer monitoring.

## Patterns still planned

- Retry with backoff
- Dead-letter processing
- Webhook ingestion
- Scheduled synchronisation
- Competing consumers
- Outbox publishing
