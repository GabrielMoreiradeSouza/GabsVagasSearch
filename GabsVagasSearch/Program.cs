using GabsVagasSearch.Database;
using GabsVagasSearch.Providers;
using GabsVagasSearch.Repositories;
using GabsVagasSearch.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Configure CORS for Vite
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowViteFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Vite defaults
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure EF Core with PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Memory Cache
builder.Services.AddMemoryCache();

// Dependency Injection
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IJobSearchService, JobSearchService>();

// Register Providers
builder.Services.AddScoped<IJobProvider, LinkedInProvider>();
builder.Services.AddScoped<IJobProvider, CathoProvider>();
builder.Services.AddScoped<IJobProvider, InfoJobsProvider>();
builder.Services.AddScoped<IJobProvider, GlassdoorProvider>();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "GabsVagasSearch API v1"));
}

app.UseHttpsRedirection();

// Enable CORS middleware
app.UseCors("AllowViteFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
