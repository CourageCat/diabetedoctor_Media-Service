using MediaService.Domain.Models;

namespace MediaService.Domain.Abstractions.Repositories;
public interface IOutboxEventConsumerRepository
{
    Task<bool> HasProcessedEventAsync(string eventId, string name, CancellationToken cancellationToken = default);
    Task CreateEventAsync(OutboxEventConsumer eventConsumer, CancellationToken cancellationToken = default);
}