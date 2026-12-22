using Integration.Application.Messaging;
using Integration.Domain.Entities;
using Integration.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Integration.Infrastructure.Messaging;

public sealed class SqlMessageBus : IMessageBus
{
    private readonly IntegrationDbContext _dbContext;

    public SqlMessageBus(IntegrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task PublishAsync(IntegrationMessage message, CancellationToken cancellationToken = default)
    {
        var duplicate = await _dbContext.Messages.AnyAsync(
            item => item.IdempotencyKey == message.IdempotencyKey,
            cancellationToken);

        if (duplicate)
        {
            return;
        }

        _dbContext.Messages.Add(message);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IntegrationMessage?> ReceiveAsync(CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.Messages
            .Where(item => item.Status == IntegrationMessageStatus.Pending)
            .OrderBy(item => item.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (message is null)
        {
            return null;
        }

        message.MarkProcessing();
        await _dbContext.SaveChangesAsync(cancellationToken);
        return message;
    }

    public async Task CompleteAsync(IntegrationMessage message, CancellationToken cancellationToken = default)
    {
        message.MarkProcessed(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task FailAsync(IntegrationMessage message, string error, CancellationToken cancellationToken = default)
    {
        message.MarkFailed(error, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
