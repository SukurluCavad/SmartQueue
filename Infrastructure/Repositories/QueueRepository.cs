using Microsoft.EntityFrameworkCore;
using SmartQueue.Application.Interfaces;
using SmartQueue.Domain.Entities;
using SmartQueue.Domain.Enums;
using SmartQueue.Infrastructure.Persistence;

namespace SmartQueue.Infrastructure.Repositories;

public class QueueRepository : IQueueRepository
{
    private readonly AppDbContext _context;

    public QueueRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(QueueItem item, CancellationToken cancellationToken = default)
    {
        await _context.QueueItems.AddAsync(item, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<QueueItem>> GetWaitingOrderedAsync(CancellationToken cancellationToken = default)
    {
        return await _context.QueueItems
            .AsNoTracking()
            .Where(x => x.Status == QueueStatus.Waiting)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<QueueItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.QueueItems
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<int> CountWaitingAheadAsync(DateTime createdAt, Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.QueueItems
            .AsNoTracking()
            .CountAsync(x => x.Status == QueueStatus.Waiting &&
                             (x.CreatedAt < createdAt || (x.CreatedAt == createdAt && x.Id.CompareTo(id) < 0)),
                        cancellationToken);
    }

    public async Task<QueueItem?> DequeueNextWithLockAsync(CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        var nextItem = await _context.QueueItems
            .FromSqlRaw(@"
                SELECT TOP (1) *
                FROM QueueItems WITH (UPDLOCK, ROWLOCK, READPAST)
                WHERE Status = 'Waiting'
                ORDER BY CreatedAt ASC, Id ASC")
            .FirstOrDefaultAsync(cancellationToken);

        if (nextItem is null)
        {
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        nextItem.StartServing();
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return nextItem;
    }

    public async Task DeleteAsync(QueueItem item, CancellationToken cancellationToken = default)
    {
        _context.QueueItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
    }
}