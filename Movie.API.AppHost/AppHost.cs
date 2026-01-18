var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Movie_API>("movie-api");

builder.Build().Run();
