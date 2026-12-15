using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

namespace PaymentService.Data;

public class AzureSqlConnectionInterceptor
    : DbConnectionInterceptor
{
    private readonly AzureCliCredential _credential =
        new(new AzureCliCredentialOptions
        {
            TenantId =
                "d46bc6fc-9dc0-4879-bd57-cfaeb6f92577"
        });

    private static readonly TokenRequestContext TokenContext =
        new(new[]
        {
            "https://database.windows.net/.default"
        });

    public override InterceptionResult ConnectionOpening(
        DbConnection connection,
        ConnectionEventData eventData,
        InterceptionResult result)
    {
        if (connection is SqlConnection sqlConnection)
        {
            var token = _credential.GetToken(TokenContext);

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
                TokenContext,
                cancellationToken);

            sqlConnection.AccessToken = token.Token;
        }

        return result;
    }
}