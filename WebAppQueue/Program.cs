using Scalar.AspNetCore;
using System.Diagnostics.Metrics;
using WebAppQueue.Initializers;
using WebAppQueue.Metrics;
using WebAppQueue.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

const int poolSize = 10;

var instances = Enumerable.Range(0, poolSize)
    .Select(x => new PemHeartService(x))
    .ToList();

// Initialize all instances concurrently
await Task.WhenAll(instances.Select(instance => instance.Initialize()));

builder.Services.AddSingleton(new BoundedServicePool<PemHeartService>(instances));

builder.Services.AddSingleton<AppMetrics>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
