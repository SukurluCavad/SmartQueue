using SmartQueue.Domain.Entities;

namespace SmartQueue.Application.Interfaces;

public interface IQueueRepository
{
    Task AddAsync(QueueItem item, CancellationToken cancellationToken = default);
    Task<List<QueueItem>> GetWaitingOrderedAsync(CancellationToken cancellationToken = default);
    Task<QueueItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> CountWaitingAheadAsync(DateTime createdAt, Guid id, CancellationToken cancellationToken = default);
    Task<QueueItem?> DequeueNextWithLockAsync(CancellationToken cancellationToken = default);
    Task DeleteAsync(QueueItem item, CancellationToken cancellationToken = default);
}