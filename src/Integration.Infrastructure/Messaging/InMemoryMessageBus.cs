using System.Collections.Concurrent;
using Integration.Application.Messaging;
using Integration.Domain.Entities;

namespace Integration.Infrastructure.Messaging;

public sealed class InMemoryMessageBus : IMessageBus
{
    private readonly ConcurrentDictionary<string, IntegrationMessage> _messages = new(StringComparer.Ordinal);
    private readonly ConcurrentQueue<string> _pendingKeys = new();

    public Task PublishAsync(IntegrationMessage message, CancellationToken cancellationToken = default)
    {
        if (_messages.TryAdd(message.IdempotencyKey, message))
        {
            _pendingKeys.Enqueue(message.IdempotencyKey);
        }

        return Task.CompletedTask;
    }

    public Task<IntegrationMessage?> ReceiveAsync(CancellationToken cancellationToken = default)
    {
        while (_pendingKeys.TryDequeue(out var key))
        {
            if (_messages.TryGetValue(key, out var message) && message.Status == IntegrationMessageStatus.Pending)
            {
                message.MarkProcessing();
                return Task.FromResult<IntegrationMessage?>(message);
            }
        }

        return Task.FromResult<IntegrationMessage?>(null);
    }

    public Task CompleteAsync(IntegrationMessage message, CancellationToken cancellationToken = default)
    {
        message.MarkProcessed(DateTimeOffset.UtcNow);
        return Task.CompletedTask;
    }

    public Task FailAsync(IntegrationMessage message, string error, CancellationToken cancellationToken = default)
    {
        message.MarkFailed(error, DateTimeOffset.UtcNow);
        return Task.CompletedTask;
    }
}
