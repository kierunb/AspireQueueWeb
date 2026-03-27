var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.WebAppQueue>("webappqueue");


builder.Build().Run();
