var builder = DistributedApplication.CreateBuilder(args);
bool useContainers = false;

IResourceBuilder<IResourceWithConnectionString> database;

if (useContainers)
{
    var sql = builder.AddSqlServer("sql")
        .WithDataVolume()                              // keep data between runs
        .WithLifetime(ContainerLifetime.Persistent);   // don't re-create the container every F5

    database = sql.AddDatabase("CleanArchitectureConn", databaseName: "CleanArchitectureDb");
}
else
{
    database = builder.AddConnectionString("CleanArchitectureConn");
}

builder.AddDotnetProject("web", "../Web/Web.csproj")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
