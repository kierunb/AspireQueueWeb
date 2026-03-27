using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebAppQueue.Metrics;
using WebAppQueue.Models;
using WebAppQueue.Services;

namespace WebAppQueue.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProcessingController : ControllerBase
{
    private readonly BoundedServicePool<PemHeartService> _pool;
    private ILogger<ProcessingController> _logger;
    private readonly AppMetrics _appMetrics;

    private static ActivitySource source = new("PemHeartService", "1.0.0");

    public ProcessingController(
        BoundedServicePool<PemHeartService> pool, 
        ILogger<ProcessingController> logger,
        AppMetrics appMetrics)
        => (_pool, _logger, _appMetrics) = (pool, logger, appMetrics);

    [HttpGet("run")] // change to HttpPost
    public async Task<IActionResult> Run(CancellationToken ct)
    {
                
        // non structured log
        _logger.LogInformation($"Niestrukturyzowany log {ct.ToString()}, {2+2}, {DateTime.Now}");


        // structured log
        _logger.LogInformation("Structured log example: {CancellationToken}, {Calculation}, {CurrentTime}", ct, 2 + 2, DateTime.Now);


        // Waits here if all 10 are busy -> no thread blocking, fully async

        _logger.LogInformation("Received request to run processing. Waiting for service lease...");

         await using var lease = await _pool.AcquireAsync(ct);
        _appMetrics.IncrementLeases();

        _logger.LogInformation("Lease acquired. Starting processing...");

        int result;

        using (Activity activity = source.StartActivity("Validation 1")!)
        {
            activity.SetTag("containerName", "TestContainer");

            var container = new Container { ContainerName = "TestContainer" };
            result = await lease.Service.Validate(container, ct);  // 5–30s operation

            using (Activity subActivity = source.StartActivity("Sub Activity")!)
            {
                await Task.Delay(500);
            }
        }

        using (Activity activity = source.StartActivity("Validation 2")!)
        {
            activity.SetTag("containerName", "TestContainer2");

            var container = new Container { ContainerName = "TestContainer2" };
            result = await lease.Service.Validate(container, ct);  // 5–30s operation
        }



        _logger.LogInformation("Processing completed. Returning result...");
        _appMetrics.DecrementLeases();
        return Ok(result);                                  // auto-returns on dispose
    }
}
