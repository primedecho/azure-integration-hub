using Integration.Domain.Exceptions;

namespace Integration.Domain.Entities;

public enum IntegrationMessageStatus
{
    Pending = 0,
    Processing = 1,
    Processed = 2,
    Failed = 3
}

public sealed class IntegrationMessage
{
    private IntegrationMessage()
    {
        MessageType = string.Empty;
        PayloadJson = string.Empty;
        CorrelationId = string.Empty;
        IdempotencyKey = string.Empty;
    }

    public Guid Id { get; private set; }

    public string MessageType { get; private set; }

    public string PayloadJson { get; private set; }

    public string CorrelationId { get; private set; }

    public string IdempotencyKey { get; private set; }

    public IntegrationMessageStatus Status { get; private set; }

    public string? Error { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? ProcessedAtUtc { get; private set; }

    public static IntegrationMessage Create(
        string messageType,
        string payloadJson,
        string correlationId,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(messageType))
        {
            throw new DomainException("A message type is required.");
        }

        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            throw new DomainException("A message payload is required.");
        }

        if (string.IsNullOrWhiteSpace(correlationId))
        {
            throw new DomainException("A correlation identifier is required.");
        }

        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new DomainException("An idempotency key is required.");
        }

        return new IntegrationMessage
        {
            Id = Guid.NewGuid(),
            MessageType = messageType.Trim(),
            PayloadJson = payloadJson,
            CorrelationId = correlationId.Trim(),
            IdempotencyKey = idempotencyKey.Trim(),
            Status = IntegrationMessageStatus.Pending,
            CreatedAtUtc = createdAtUtc
        };
    }

    public void MarkProcessing()
    {
        if (Status != IntegrationMessageStatus.Pending)
        {
            throw new DomainException("Only a pending message can be processed.");
        }

        Status = IntegrationMessageStatus.Processing;
        Error = null;
    }

    public void MarkProcessed(DateTimeOffset processedAtUtc)
    {
        if (Status != IntegrationMessageStatus.Processing)
        {
            throw new DomainException("Only a processing message can be completed.");
        }

        Status = IntegrationMessageStatus.Processed;
        ProcessedAtUtc = processedAtUtc;
        Error = null;
    }

    public void MarkFailed(string error, DateTimeOffset processedAtUtc)
    {
        Status = IntegrationMessageStatus.Failed;
        Error = string.IsNullOrWhiteSpace(error) ? "Message processing failed." : error.Trim();
        ProcessedAtUtc = processedAtUtc;
    }
}
