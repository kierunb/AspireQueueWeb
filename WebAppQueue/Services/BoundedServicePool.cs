using System.Threading.Channels;

namespace WebAppQueue.Services;

// Disposable lease, consumer uses "await using"
public sealed class PooledLease<T> : IAsyncDisposable
{
    private readonly BoundedServicePool<T> _pool;
    public T Service { get; }

    internal PooledLease(T service, BoundedServicePool<T> pool)
        => (Service, _pool) = (service, pool);

    public ValueTask DisposeAsync()
    {
        return _pool.ReturnAsync(Service); // ValueTask, no alloc
    }
}

public class BoundedServicePool<T>
{
    private readonly Channel<T> _instances;

    public BoundedServicePool(IEnumerable<T> instances)
    {
        _instances = Channel.CreateBounded<T>(instances.Count());

        foreach (var instance in instances)
            _instances.Writer.TryWrite(instance);
    }

    public async Task<PooledLease<T>> AcquireAsync(CancellationToken ct = default)
    {
        // Waits here when empty (all 10 in use) 
        var instance = await _instances.Reader.ReadAsync(ct);
        return new PooledLease<T>(instance, this);
    }

    internal ValueTask ReturnAsync(T instance)
    {
        // Channel capacity == pool size, so this always succeeds immediately
        // No need for async - TryWrite
        _instances.Writer.TryWrite(instance);
        return ValueTask.CompletedTask;
    }
}
