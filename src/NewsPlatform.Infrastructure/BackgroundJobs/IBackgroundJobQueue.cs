namespace NewsPlatform.Infrastructure.BackgroundJobs;

/// <summary>
/// In-process background job queue backed by System.Threading.Channels.
/// Bounded capacity provides back-pressure — callers await if queue is full.
/// For cross-process durability upgrade to a persistent broker (Redis Streams, RabbitMQ, etc.)
/// </summary>
public interface IBackgroundJobQueue
{
    ValueTask EnqueueAsync(Func<IServiceProvider, CancellationToken, ValueTask> workItem,
        CancellationToken cancellationToken = default);

    ValueTask<Func<IServiceProvider, CancellationToken, ValueTask>> DequeueAsync(
        CancellationToken cancellationToken);

    int Count { get; }
}
