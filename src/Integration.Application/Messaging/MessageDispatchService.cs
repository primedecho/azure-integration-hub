using Microsoft.Extensions.Logging;

namespace Integration.Application.Messaging;

public interface IMessageDispatchService
{
    Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default);
}

public sealed class MessageDispatchService : IMessageDispatchService
{
    private readonly IMessageBus _messageBus;
    private readonly IEnumerable<IMessageProcessor> _processors;
    private readonly ILogger<MessageDispatchService> _logger;

    public MessageDispatchService(
        IMessageBus messageBus,
        IEnumerable<IMessageProcessor> processors,
        ILogger<MessageDispatchService> logger)
    {
        _messageBus = messageBus;
        _processors = processors;
        _logger = logger;
    }

    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        var message = await _messageBus.ReceiveAsync(cancellationToken);
        if (message is null)
        {
            return false;
        }

        var processor = _processors.FirstOrDefault(item => item.CanProcess(message.MessageType));
        if (processor is null)
        {
            await _messageBus.FailAsync(message, $"No processor is registered for '{message.MessageType}'.", cancellationToken);
            return true;
        }

        try
        {
            await processor.ProcessAsync(message, cancellationToken);
            await _messageBus.CompleteAsync(message, cancellationToken);
            _logger.LogInformation(
                "Processed message {MessageId} of type {MessageType} with correlation {CorrelationId}.",
                message.Id,
                message.MessageType,
                message.CorrelationId);
        }
        catch (Exception exception)
        {
            await _messageBus.FailAsync(message, exception.Message, cancellationToken);
            _logger.LogError(exception, "Failed to process message {MessageId}.", message.Id);
        }

        return true;
    }
}
