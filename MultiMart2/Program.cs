using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using MultiMart2;
using MultiMart2.Data;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ CORS configuration — allow both HTTP and HTTPS frontend origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendApp", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5175",  // ✅ Fix: Include HTTP version
            "http://localhost:5173",
            "https://localhost:5174",
            "https://localhost:5175",
            "https://localhost:5176",
            "https://localhost:5177",
            "https://localhost:5178"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials(); // Optional: Use if you're sending cookies or auth headers
    });
});

// ✅ Entity Framework configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ✅ Middleware setup
app.UseRouting();                // Must be before CORS and endpoints
app.UseCors("AllowFrontendApp"); // Apply CORS policy

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();            // Maps your API endpoints

app.Run();
