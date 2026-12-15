using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;

var connectionString =
    "Server=tcp:dhanashristudy.database.windows.net,1433;" +
    "Database=OrderDb;" +
    "Encrypt=True;" +
    "TrustServerCertificate=False;";

var credential = new AzureCliCredential();

var token = await credential.GetTokenAsync(
    new TokenRequestContext(
        new[]
        {
            "https://database.windows.net/.default"
        }));

using var connection = new SqlConnection(connectionString);

connection.AccessToken = token.Token;

await connection.OpenAsync();

Console.WriteLine("Azure SQL Connected Successfully!");

using var command = new SqlCommand(
    "SELECT DB_NAME()",
    connection);

var databaseName = await command.ExecuteScalarAsync();

Console.WriteLine($"Connected Database: {databaseName}");