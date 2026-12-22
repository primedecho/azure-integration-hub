using Integration.Domain.Entities;

namespace Integration.Application.Messaging;

public interface IMessageBus
{
    Task PublishAsync(IntegrationMessage message, CancellationToken cancellationToken = default);

    Task<IntegrationMessage?> ReceiveAsync(CancellationToken cancellationToken = default);

    Task CompleteAsync(IntegrationMessage message, CancellationToken cancellationToken = default);

    Task FailAsync(IntegrationMessage message, string error, CancellationToken cancellationToken = default);
}
