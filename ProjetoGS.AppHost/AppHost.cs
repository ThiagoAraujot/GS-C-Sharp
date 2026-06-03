var builder = DistributedApplication.CreateBuilder(args);

// MySQL as a connection-string resource (no container, no Docker — Rule 3 / Property 8).
// The "spacetechcatalog" connection string is read from AppHost configuration
// (appsettings / user-secrets) and exposed as an Aspire resource (Requirements 1.4, 1.5).
var mysql = builder.AddConnectionString("spacetechcatalog");

// The ApiService owns all database access; the connection string is injected as
// ConnectionStrings__spacetechcatalog via WithReference (Requirements 1.2, 2.6).
var api = builder.AddProject<Projects.ProjetoGS_ApiService>("apiservice")
                 .WithReference(mysql);

// The Web front-end resolves the API base URL through Aspire service discovery
// ("https+http://apiservice") and waits for the API to be ready before starting
// (Requirements 1.6, 9.1).
builder.AddProject<Projects.ProjetoGS_Web>("webfrontend")
       .WithReference(api)
       .WaitFor(api);

builder.Build().Run();
