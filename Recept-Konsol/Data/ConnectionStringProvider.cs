using Microsoft.Extensions.Configuration;

namespace Recept.Data;

// Hämtar connectionstringen så att den aldrig behöver stå i koden.
// Den läses från user-secrets, under nyckeln DB_CONNECTION.
public static class ConnectionStringProvider
{
    private const string ConnectionKey = "DB_CONNECTION";

    public static string GetConnectionString()
    {
        IConfiguration configuration = new ConfigurationBuilder()
        .AddUserSecrets<RecipeConnectionMarker>(optional: true)
        .Build();

        string? connectionString = configuration[ConnectionKey];

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Hittar ingen connectionstring. Kör: " +
                "dotnet user-secrets set 'DB_CONNECTION' '<din connectionstring>' --project Recept-Konsol");
        }

        return connectionString;
    }
}

// Tom klass som bara visar vilket projekt user-secrets ska läsas från.
internal sealed class RecipeConnectionMarker { }
