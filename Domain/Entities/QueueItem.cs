using SmartQueue.Domain.Enums;

namespace SmartQueue.Domain.Entities;

public class QueueItem
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public QueueStatus Status { get; private set; }

    private QueueItem() { }

    public QueueItem(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Müştəri adı boş ola bilməz.", nameof(name));

        Id = Guid.NewGuid();
        Name = name.Trim();
        CreatedAt = DateTime.UtcNow;
        Status = QueueStatus.Waiting;
    }

    public void StartServing()
    {
        if (Status != QueueStatus.Waiting)
            throw new InvalidOperationException("Yalnız gözləyən müştəri xidmətə çağırıla bilər.");

        Status = QueueStatus.Serving;
    }

    public void Complete()
    {
        if (Status != QueueStatus.Serving)
            throw new InvalidOperationException("Yalnız xidmət olunan müştəri tamamlana bilər.");

        Status = QueueStatus.Completed;
    }
}