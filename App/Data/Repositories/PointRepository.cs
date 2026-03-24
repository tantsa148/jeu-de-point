using Npgsql;
using App.Models;
using System.Collections.Generic;

namespace App.Data.Repositories;

public class PointRepository : DatabaseRepository
{
    public void Create(PointJoueur p)
    {
        const string query = "INSERT INTO point (x, y, joueur, id_jeux) VALUES (@x, @y, @j, @idJ)";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("x", p.X);
        cmd.Parameters.AddWithValue("y", p.Y);
        cmd.Parameters.AddWithValue("j", p.Joueur);
        cmd.Parameters.AddWithValue("idJ", p.IdJeux);

        cmd.ExecuteNonQuery();
    }

    public List<PointJoueur> GetByJeu(int idJeu)
    {
        var points = new List<PointJoueur>();
        const string query = "SELECT id_point, x, y, joueur, id_jeux FROM point WHERE id_jeux = @idJ";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("idJ", idJeu);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            points.Add(new PointJoueur {
                IdPoint = reader.GetInt32(0),
                X = reader.GetInt32(1),
                Y = reader.GetInt32(2),
                Joueur = reader.GetInt32(3),
                IdJeux = reader.GetInt32(4)
            });
        }
        return points;
    }
    public void Delete(int idPoint)
    {
        const string query = "DELETE FROM point WHERE id_point = @id";
        using var conn = CreateConnection();
        conn.Open();
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", idPoint);
        cmd.ExecuteNonQuery();
    }
}