using Azure.Messaging.ServiceBus;

var connectionString =
    Environment.GetEnvironmentVariable(
        "ServiceBus__ConnectionString")
    ?? throw new InvalidOperationException(
        "Service Bus connection string is missing.");


var processorClient =
    new ServiceBusClient(connectionString);

var processor =
    processorClient.CreateProcessor(
        "orders-topic",
        "email-subscription");

processor.ProcessMessageAsync += async args =>
{
    var body =
      args.Message.Body.ToString();

    Console.WriteLine("--------------------------------");
    Console.WriteLine("EMAIL SERVICE");
    Console.WriteLine(body);
    Console.WriteLine("Email Sent");
    Console.WriteLine("--------------------------------");

  //  await args.CompleteMessageAsync(
    //    args.Message);
};

processor.ProcessErrorAsync += args =>
{
    Console.WriteLine(args.Exception);

    return Task.CompletedTask;
};

await processor.StartProcessingAsync();

Console.WriteLine(
    "Email Service Listening...");

Console.ReadLine();