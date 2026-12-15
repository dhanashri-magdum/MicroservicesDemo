using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Azure SQL
builder.Services.AddDbContext<AppDbContext>(options =>
{
   

   options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        });});

// Azure Service Bus
builder.Services.AddSingleton<ServiceBusClient>(sp =>
{
    var configuration =
        sp.GetRequiredService<IConfiguration>();

    var namespaceName =
        configuration["ServiceBus:FullyQualifiedNamespace"]
        ?? throw new InvalidOperationException(
            "Service Bus namespace missing");

    return new ServiceBusClient(
        namespaceName,
        new DefaultAzureCredential());
});

// Publisher
builder.Services.AddSingleton<
    IMessagePublisher,
    MessagePublisher>();

var app = builder.Build();

// Swagger only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();