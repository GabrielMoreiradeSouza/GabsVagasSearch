var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.GabsVagasSearch>("gabsvagassearch");

builder.Build().Run();
