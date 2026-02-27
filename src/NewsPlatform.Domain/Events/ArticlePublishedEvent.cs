namespace NewsPlatform.Domain.Events;

public record ArticlePublishedEvent(Guid ArticleId, Guid PublishedByUserId, DateTime PublishedAt) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
