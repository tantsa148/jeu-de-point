namespace App.Models;

public class PointJoueur
{
    public int IdPoint { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Joueur { get; set; } // 1 ou 2
    public int IdJeux { get; set; }

    public PointJoueur() { }

    public PointJoueur(int x, int y, int joueur, int idJeux)
    {
        X = x;
        Y = y;
        Joueur = joueur;
        IdJeux = idJeux;
    }
}