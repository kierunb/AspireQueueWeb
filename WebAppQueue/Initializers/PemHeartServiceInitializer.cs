using WebAppQueue.Services;

namespace WebAppQueue.Initializers;

public class PemHeartServiceInitializer : IHostedService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<PemHeartServiceInitializer> _logger;

    public PemHeartServiceInitializer(IServiceProvider sp,
        ILogger<PemHeartServiceInitializer> logger)
        => (_sp, _logger) = (sp, logger);

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var pool = _sp.GetRequiredService<BoundedServicePool<PemHeartService>>();

        
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
 
}
