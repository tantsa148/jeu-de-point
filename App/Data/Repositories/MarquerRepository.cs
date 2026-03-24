using Npgsql;
using App.Models;
using System.Collections.Generic;

namespace App.Data.Repositories;

public class MarquerRepository : DatabaseRepository
{
    public void Create(Marquer m)
    {
        const string query = @"
            INSERT INTO marquer (id_jeux, joueur, x1, y1, x2, y2, x3, y3, x4, y4, x5, y5) 
            VALUES (@idJ, @j, @x1, @y1, @x2, @y2, @x3, @y3, @x4, @y4, @x5, @y5)";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("idJ", m.IdJeux);
        cmd.Parameters.AddWithValue("j", m.Joueur);
        cmd.Parameters.AddWithValue("x1", m.X1); cmd.Parameters.AddWithValue("y1", m.Y1);
        cmd.Parameters.AddWithValue("x2", m.X2); cmd.Parameters.AddWithValue("y2", m.Y2);
        cmd.Parameters.AddWithValue("x3", m.X3); cmd.Parameters.AddWithValue("y3", m.Y3);
        cmd.Parameters.AddWithValue("x4", m.X4); cmd.Parameters.AddWithValue("y4", m.Y4);
        cmd.Parameters.AddWithValue("x5", m.X5); cmd.Parameters.AddWithValue("y5", m.Y5);

        cmd.ExecuteNonQuery();
    }

    public List<Marquer> GetByJeu(int idJeu)
    {
        var liste = new List<Marquer>();
        const string query = "SELECT * FROM marquer WHERE id_jeux = @idJ";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("idJ", idJeu);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            liste.Add(new Marquer
            {
                IdMarquer = reader.GetInt32(0),
                IdJeux = reader.GetInt32(1),
                Joueur = reader.GetInt32(2),
                X1 = reader.GetInt32(3), Y1 = reader.GetInt32(4),
                X2 = reader.GetInt32(5), Y2 = reader.GetInt32(6),
                X3 = reader.GetInt32(7), Y3 = reader.GetInt32(8),
                X4 = reader.GetInt32(9), Y4 = reader.GetInt32(10),
                X5 = reader.GetInt32(11), Y5 = reader.GetInt32(12)
            });
        }
        return liste;
    }
}