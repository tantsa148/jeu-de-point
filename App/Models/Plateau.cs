namespace App.Models;

public class Plateau
{
    public int IdPlateau { get; set; }
    public int Largeur { get; set; }
    public int Hauteur { get; set; }

    // Optionnel : un constructeur pratique
    public Plateau(int largeur, int hauteur)
    {
        Largeur = largeur;
        Hauteur = hauteur;
    }

    public Plateau() { } // Nécessaire pour certains outils de mapping
}