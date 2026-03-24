using Npgsql;
using App.Models;

namespace App.Data.Repositories;

public class JeuRepository : DatabaseRepository
{
    public void Create(Jeu jeu)
    {
        const string query = @"
            INSERT INTO jeux (id_plateau, nb_joueur, date_creation) 
            VALUES (@idP, @nbJ, @date) 
            RETURNING id_jeu";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        
        // Liaison des paramètres
        cmd.Parameters.AddWithValue("idP", jeu.IdPlateau);
        cmd.Parameters.AddWithValue("nbJ", jeu.NbJoueur);
        cmd.Parameters.AddWithValue("date", jeu.DateCreation);

        // Récupération de l'ID généré
        var result = cmd.ExecuteScalar();
        if (result != null)
        {
            jeu.IdJeu = Convert.ToInt32(result);
        }
    }
}