using SmartQueue.Application.DTOs;

namespace SmartQueue.Application.Interfaces;

public interface IQueueService
{
    Task<QueueItemDto> EnqueueAsync(EnqueueCustomerRequest request, CancellationToken cancellationToken = default);
    Task<List<QueueItemDto>> GetWaitingQueueAsync(CancellationToken cancellationToken = default);
    Task<CustomerPositionDto?> GetCustomerStatusAndPositionAsync(Guid id, CancellationToken cancellationToken = default);
    Task<QueueItemDto?> CallNextAsync(CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}