namespace App.Models;

public class Jeu
{
    public int IdJeu { get; set; }
    public int IdPlateau { get; set; }
    public int NbJoueur { get; set; }
    public DateTime DateCreation { get; set; }

    public Jeu() 
    {
        DateCreation = DateTime.Now; // Par défaut à la date du jour
    }

    public Jeu(int idPlateau, int nbJoueur) : this()
    {
        IdPlateau = idPlateau;
        NbJoueur = nbJoueur;
    }
}