using System.Diagnostics.Metrics;

namespace WebAppQueue.Metrics;

public class AppMetrics
{
    private readonly IMeterFactory _meterFactory;
    private readonly Counter<int> _leasesCounter;


    public AppMetrics(IMeterFactory meterFactory)
    {
        _meterFactory = meterFactory;
        var meter = meterFactory.Create("PemHeart.Metrics");
        _leasesCounter = meter.CreateCounter<int>(
                "leases-acquired", description: "Number of service leases acquired");

       
    }

    public void IncrementLeases() => _leasesCounter.Add(1);
    public void DecrementLeases() => _leasesCounter.Add(-1);
}
