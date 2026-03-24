using Npgsql;

namespace App.Data.Repositories;

public class DatabaseRepository
{
    /// <summary>
    /// Génère la chaîne de connexion de manière sécurisée et structurée.
    /// </summary>
    private string GetConnectionString()
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = "localhost",
            Port = 5432,
            Username = "postgres",
            Password = "root", // Votre mot de passe actuel
            Database = "jeu_point",
            Pooling = true,     // Optionnel : active le pool de connexions pour de meilleures perfs
            TrustServerCertificate = true // Utile si vous avez des soucis de SSL en local
        };

        return builder.ConnectionString;
    }

    /// <summary>
    /// Teste si la base de données répond bien.
    /// </summary>
    public bool TestConnection()
    {
        try
        {
            using var conn = new NpgsqlConnection(GetConnectionString());
            conn.Open();
            return true;
        }
        catch (Exception ex)
        {
            // Vous pouvez logger l'erreur 'ex.Message' ici si besoin
            return false;
        }
    }

    /// <summary>
    /// Fournit une nouvelle instance de connexion prête à l'emploi.
    /// </summary>
    public NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(GetConnectionString());
    }
}