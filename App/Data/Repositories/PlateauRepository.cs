using Npgsql;
using App.Models;

namespace App.Data.Repositories;

// On ajoute ": DatabaseRepository" pour hériter des méthodes de connexion
public class PlateauRepository : DatabaseRepository 
{
    public void Create(Plateau plateau)
    {
        const string query = "INSERT INTO plateau (largeur, hauteur) VALUES (@l, @h) RETURNING id_plateau";

        // On utilise la méthode 'CreateConnection()' héritée de DatabaseRepository
        using var conn = CreateConnection(); 
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        
        // Utilisation de paramètres sécurisés
        cmd.Parameters.AddWithValue("l", plateau.Largeur);
        cmd.Parameters.AddWithValue("h", plateau.Hauteur);

        // On récupère l'ID généré par la base de données (PostgreSQL retourne un int ou long)
        var result = cmd.ExecuteScalar();
        if (result != null)
        {
            plateau.IdPlateau = Convert.ToInt32(result);
        }
    }
}