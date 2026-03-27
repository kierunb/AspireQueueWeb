using WebAppQueue.Models;

namespace WebAppQueue.Services;

public class PemHeartService
{

    private int _id;
    private bool _isInitilized = false;

    public PemHeartService(int id) => _id = id;

    // ta metode musimy wolac przy starcie aplikacji
    public async Task<PemHeartService> Initialize(CancellationToken ct = default)
    {
        await Task.Run(() => 
        {
            Console.WriteLine($"Initilizing service {_id}... {DateTime.Now}");
            
            // Call synchronous code
            Thread.Sleep(5_000);
            _isInitilized = true;
            Console.WriteLine($"Service initialized {DateTime.Now}");
        }, ct);

        return this;

    }


    public async Task<int> Validate(Container container, CancellationToken ct = default)
    {
        await Task.Run(async () =>
        {
            Console.WriteLine($"Processing container {container.ContainerName}. Service ID: {_id}");

            // Call synchronous code
            await Task.Delay(5_000);
            Console.WriteLine($"Container {container.ContainerName} processed. Service ID: {_id}");
        }, ct);

        return 0;
    }
}
