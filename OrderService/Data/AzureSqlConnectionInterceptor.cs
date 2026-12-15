using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

namespace OrderService.Data;

public class AzureSqlConnectionInterceptor
    : DbConnectionInterceptor
{
    private readonly AzureCliCredential _credential = new();

    public override InterceptionResult ConnectionOpening(
        DbConnection connection,
        ConnectionEventData eventData,
        InterceptionResult result)
    {
        if (connection is SqlConnection sqlConnection)
        {
            var token = _credential.GetToken(
                new TokenRequestContext(
                    new[]
                    {
                        "https://database.windows.net/.default"
                    }));

            sqlConnection.AccessToken = token.Token;
        }

        return result;
    }

    public override async ValueTask<InterceptionResult>
        ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
    {
        if (connection is SqlConnection sqlConnection)
        {
            var token = await _credential.GetTokenAsync(
                new TokenRequestContext(
                    new[]
                    {
                        "https://database.windows.net/.default"
                    }),
                cancellationToken);

            sqlConnection.AccessToken = token.Token;
        }

        return result;
    }
}