using Npgsql;
using App.Models;
using System.Collections.Generic;

namespace App.Data.Repositories;

public class JeuDetailsRepository : DatabaseRepository
{
    public List<JeuDetails> GetAll()
    {
        var liste = new List<JeuDetails>();
        const string query = "SELECT id_jeu, id_plateau, nb_joueur, date_creation, largeur, hauteur FROM v_details_jeux ORDER BY date_creation DESC";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            liste.Add(new JeuDetails
            {
                IdJeu = reader.GetInt32(0),
                IdPlateau = reader.GetInt32(1),
                NbJoueur = reader.GetInt32(2),
                DateCreation = reader.GetDateTime(3),
                Largeur = reader.GetInt32(4),
                Hauteur = reader.GetInt32(5)
            });
        }

        return liste;
    }
    public JeuDetails GetById(int idJeu)
    {
        const string query = "SELECT id_jeu, id_plateau, nb_joueur, date_creation, largeur, hauteur FROM v_details_jeux WHERE id_jeu = @id";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", idJeu);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new JeuDetails
            {
                IdJeu = reader.GetInt32(0),
                IdPlateau = reader.GetInt32(1),
                NbJoueur = reader.GetInt32(2),
                DateCreation = reader.GetDateTime(3),
                Largeur = reader.GetInt32(4),
                Hauteur = reader.GetInt32(5)
            };
        }

        return null; // Retourne null si l'ID n'existe pas
    }
}