using Microsoft.EntityFrameworkCore;
using NetCoreApi.Data;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicyName = "AllowAll";

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Connection String
var cs = builder.Configuration.GetConnectionString("Default");

// DbContext (Pomelo MySQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        cs,
        ServerVersion.AutoDetect(cs)
    )
);

// Controllers
builder.Services.AddControllers();

// Swagger (NET 8)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    Console.WriteLine($"ENV: {app.Environment.EnvironmentName}");
}

app.UseHttpsRedirection();

app.UseCors(CorsPolicyName);

app.MapControllers();

app.Run();
