using Integration.Domain.Entities;

namespace Integration.Application.Messaging;

public interface IMessageProcessor
{
    bool CanProcess(string messageType);

    Task ProcessAsync(IntegrationMessage message, CancellationToken cancellationToken = default);
}
