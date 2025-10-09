using System;

var requiredVars = new[] {
    "ASPNETCORE_URLS",
    "ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL",
    "ASPIRE_DASHBOARD_OTLP_HTTP_ENDPOINT_URL"
};
foreach (var v in requiredVars)
{
    if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(v)))
    {
        Console.Error.WriteLine($"ERROR: Required environment variable '{v}' is not set. Application cannot start.");
        Environment.Exit(1);
    }
}

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.OrchardCoreCMS_rgc_Web>("orchardcorecms-rgc-web");

builder.Build().Run();
