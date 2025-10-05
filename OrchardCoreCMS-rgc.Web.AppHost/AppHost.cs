var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.OrchardCoreCMS_rgc_Web>("orchardcorecms-rgc-web");

builder.Build().Run();
