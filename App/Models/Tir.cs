namespace App.Models;

public class Tir
{
    public int IdTir { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Joueur { get; set; }
    public int IdJeux { get; set; }

    public Tir() { }

    public Tir(int x, int y, int joueur, int idJeux)
    {
        X = x;
        Y = y;
        Joueur = joueur;
        IdJeux = idJeux;
    }
}