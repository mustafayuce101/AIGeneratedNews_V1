namespace NewsPlatform.Domain.Events;

public record ArticleCreatedEvent(Guid ArticleId, Guid AuthorId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
