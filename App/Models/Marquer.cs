namespace App.Models;

public class Marquer
{
    public int IdMarquer { get; set; }
    public int IdJeux { get; set; }
    public int Joueur { get; set; }

    // Coordonnées des 5 points qui forment l'alignement
    public int X1 { get; set; }
    public int Y1 { get; set; }
    public int X2 { get; set; }
    public int Y2 { get; set; }
    public int X3 { get; set; }
    public int Y3 { get; set; }
    public int X4 { get; set; }
    public int Y4 { get; set; }
    public int X5 { get; set; }
    public int Y5 { get; set; }

    public Marquer() { }

    public Marquer(int idJeux, int joueur, int[] x, int[] y)
    {
        IdJeux = idJeux;
        Joueur = joueur;
        
        // On assigne les coordonnées depuis les tableaux reçus
        // Assurez-vous que les tableaux x et y ont bien 5 éléments
        X1 = x[0]; Y1 = y[0];
        X2 = x[1]; Y2 = y[1];
        X3 = x[2]; Y3 = y[2];
        X4 = x[3]; Y4 = y[3];
        X5 = x[4]; Y5 = y[4];
    }
}