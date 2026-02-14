const string healthCheckEndpoint = "/health";

var builder = DistributedApplication.CreateBuilder(args);

var databaseServer = builder.AddAzurePostgresFlexibleServer("sql")
    .WithPasswordAuthentication()
    //.WithHttpHealthCheck(healthCheckEndpoint)
    .RunAsContainer(c => c.WithLifetime(ContainerLifetime.Persistent));

var cache = builder.AddRedis("cache")
    //.WithHealthCheck(healthCheckEndpoint)
    .WithLifetime(ContainerLifetime.Session);

var apiService = builder.AddProject<Projects.Music_ApiService>("apiservice")
    .WithHttpHealthCheck(healthCheckEndpoint)
    .WaitFor(databaseServer)
    .WithReference(databaseServer);

builder.AddProject<Projects.Music_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck(healthCheckEndpoint)
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

await builder.Build().RunAsync();
