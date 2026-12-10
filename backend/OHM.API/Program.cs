
using Microsoft.EntityFrameworkCore;
using OHM.Infrastructure.Persistence;
using OHM.Application.Interfaces;
using OHM.Application.Services;
using OHM.Infrastructure.Repositories;
using OHM.Infrastructure.AI;

var builder = WebApplication.CreateBuilder(args);

// Allow the React development frontend to communicate with the API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
// Configure communication with the Python AI engine.
builder.Services.AddHttpClient<IAnomalyDetectionClient, AnomalyDetectionClient>(
    client =>
    {
        client.BaseAddress = new Uri("http://localhost:8000/");
        client.Timeout = TimeSpan.FromSeconds(30);
    });
// Configure SQL Server database connection.
builder.Services.AddDbContext<OHMDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("OHMDatabase")));

// Register application services and repositories.
builder.Services.AddScoped<IEquipmentRepository, EquipmentRepository>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();

// Sensor services
builder.Services.AddScoped<ISensorRepository, SensorRepository>();
builder.Services.AddScoped<ISensorReadingRepository, SensorReadingRepository>();

builder.Services.AddScoped<
    IAnomalyAssessmentRepository,
    AnomalyAssessmentRepository>();

builder.Services.AddScoped<SensorService>();
builder.Services.AddScoped<SensorReadingService>();
builder.Services.AddScoped<AnomalyAnalysisService>();
// Register API controllers and Swagger.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();

// Enable CORS for the React frontend.
app.UseCors("ReactFrontend");

// Enable API documentation in development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

// Map controller routes.
app.MapControllers();

// Application health endpoint.
app.MapGet("/", () => Results.Ok(new
{
    Application = "OHM IntelliSense AI",
    Status = "Running",
    Version = "1.0.0",
    Description = "Industrial Equipment Intelligence Platform"
}))
.WithName("GetApplicationStatus");

app.Run();
