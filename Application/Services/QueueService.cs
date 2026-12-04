using SmartQueue.Application.DTOs;
using SmartQueue.Application.Interfaces;
using SmartQueue.Domain.Entities;
using SmartQueue.Domain.Enums;

namespace SmartQueue.Application.Services;

public class QueueService : IQueueService
{
    private readonly IQueueRepository _repository;

    public QueueService(IQueueRepository repository)
    {
        _repository = repository;
    }

    public async Task<QueueItemDto> EnqueueAsync(EnqueueCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var item = new QueueItem(request.Name);
        await _repository.AddAsync(item, cancellationToken);

        return MapToDto(item);
    }

    public async Task<List<QueueItemDto>> GetWaitingQueueAsync(CancellationToken cancellationToken = default)
    {
        var waitingItems = await _repository.GetWaitingOrderedAsync(cancellationToken);
        return waitingItems.Select(MapToDto).ToList();
    }

    public async Task<CustomerPositionDto?> GetCustomerStatusAndPositionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return null;

        if (item.Status != QueueStatus.Waiting)
        {
            return new CustomerPositionDto(
                item.Id,
                item.Name,
                item.Status.ToString(),
                Position: null,
                PeopleAhead: 0
            );
        }

        var aheadCount = await _repository.CountWaitingAheadAsync(item.CreatedAt, item.Id, cancellationToken);

        return new CustomerPositionDto(
            item.Id,
            item.Name,
            item.Status.ToString(),
            Position: aheadCount + 1,
            PeopleAhead: aheadCount
        );
    }

    public async Task<QueueItemDto?> CallNextAsync(CancellationToken cancellationToken = default)
    {
        var nextItem = await _repository.DequeueNextWithLockAsync(cancellationToken);
        return nextItem is null ? null : MapToDto(nextItem);
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return false;

        await _repository.DeleteAsync(item, cancellationToken);
        return true;
    }

    private static QueueItemDto MapToDto(QueueItem item) =>
        new(item.Id, item.Name, item.CreatedAt, item.Status.ToString());
}