using Npgsql;
using App.Models;
using System.Collections.Generic;

namespace App.Data.Repositories;

public class TirRepository : DatabaseRepository
{
    public void Create(Tir tir)
    {
        const string query = "INSERT INTO tir (x, y, joueur, id_jeux) VALUES (@x, @y, @joueur, @idJeux) RETURNING id_tir";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("x", tir.X);
        cmd.Parameters.AddWithValue("y", tir.Y);
        cmd.Parameters.AddWithValue("joueur", tir.Joueur);
        cmd.Parameters.AddWithValue("idJeux", tir.IdJeux);

        var result = cmd.ExecuteScalar();
        if (result != null)
        {
            tir.IdTir = Convert.ToInt32(result);
        }
    }

    public List<Tir> GetByJeu(int idJeu)
    {
        var tirs = new List<Tir>();
        const string query = "SELECT id_tir, x, y, joueur, id_jeux FROM tir WHERE id_jeux = @idJ";

        using var conn = CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("idJ", idJeu);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            tirs.Add(new Tir
            {
                IdTir = reader.GetInt32(0),
                X = reader.GetInt32(1),
                Y = reader.GetInt32(2),
                Joueur = reader.GetInt32(3),
                IdJeux = reader.GetInt32(4)
            });
        }
        return tirs;
    }
}