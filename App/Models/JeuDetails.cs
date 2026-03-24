namespace App.Models;

public class JeuDetails
{
    public int IdJeu { get; set; }
    public int IdPlateau { get; set; }
    public int NbJoueur { get; set; }
    public DateTime DateCreation { get; set; }
    public int Largeur { get; set; }
    public int Hauteur { get; set; }

    // Une petite propriété calculée pour l'affichage
    public string DescriptionPlateau => $"{Largeur} x {Hauteur}";

    public int CurrentJoueur { get; set; } = 1;
    public bool IsPlacementMode { get; set; } = false;
}