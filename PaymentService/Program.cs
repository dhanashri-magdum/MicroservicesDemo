using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PaymentService.Data;
using PaymentService.Services;

var builder = Host.CreateApplicationBuilder(args);

// Azure SQL Authentication
builder.Services.AddSingleton<
    AzureSqlConnectionInterceptor>();

// EF Core
builder.Services.AddDbContext<PaymentDbContext>(
    (sp, options) =>
    {
        var interceptor =
            sp.GetRequiredService<
                AzureSqlConnectionInterceptor>();

        options.UseSqlServer(
    builder.Configuration.GetConnectionString("PaymentDb"),
    sqlOptions =>
    {
        sqlOptions.MigrationsHistoryTable(
            "__PaymentMigrationsHistory");
    });

        options.AddInterceptors(interceptor);
        options.AddInterceptors(interceptor);
    });

// Service Bus
builder.Services.AddSingleton<ServiceBusClient>(sp =>
{
    var config =
        sp.GetRequiredService<
            Microsoft.Extensions.Configuration.IConfiguration>();

    var namespaceName =
        config["ServiceBus:FullyQualifiedNamespace"]
        ?? throw new InvalidOperationException(
            "Service Bus namespace missing");

    var credential = new AzureCliCredential(
        new AzureCliCredentialOptions
        {
            TenantId =
                "d46bc6fc-9dc0-4879-bd57-cfaeb6f92577"
        });

    return new ServiceBusClient(
        namespaceName,
        credential);
});

// Payment processing
builder.Services.AddScoped<PaymentProcessor>();

// Background worker
builder.Services.AddHostedService<PaymentWorker>();

builder.Services.AddSingleton<PaymentGatewaySimulator>();

builder.Services.AddSingleton<PaymentGatewayResilience>();

await builder.Build().RunAsync();
