var builder = DistributedApplication.CreateBuilder(args);

// The projects Aspire starts, by path from this project's folder.
string ProjectPath(string relativePath) => Path.GetFullPath(Path.Combine(builder.AppHostDirectory, relativePath));

// The Web API exports its OpenTelemetry data (ASP.NET Core, Arcanic.Endpoints, Arcanic.Mediator, Arcanic.Repository
// and EF Core) over OTLP; Aspire points it at the dashboard through the OTEL_* environment variables, so a request
// traces as endpoint > command > repository > SQL with no extra setup.
// OTEL_SEMCONV_STABILITY_OPT_IN=database names EF Core's SQL spans after the statement (INSERT, SELECT, ...) and puts
// the SQL in db.query.text. The SQLite database is a file next to the Web API (its connection string, appsettings.json),
// so nothing else needs to run: no container, no Docker.
builder.AddDotnetProject("webapi", ProjectPath("../../src/CleanArchitecture.WebApi/CleanArchitecture.WebApi.csproj"))
    .WithEnvironment("OTEL_SEMCONV_STABILITY_OPT_IN", "database");

builder.Build().Run();
