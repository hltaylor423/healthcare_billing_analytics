using api.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        $"Host={Environment.GetEnvironmentVariable("API_DB_HOST")};Port={Environment.GetEnvironmentVariable("API_DB_PORT")};Database={Environment.GetEnvironmentVariable("API_DB_NAME")};Username={Environment.GetEnvironmentVariable("API_DB_USER")};Password={Environment.GetEnvironmentVariable("API_DB_PASSWORD")}"
    ));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();