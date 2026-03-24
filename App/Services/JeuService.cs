using App.Models;
using App.Data.Repositories;

namespace App.Services;

public class JeuService
{
    private readonly JeuRepository _jeuRepository = new JeuRepository();

    public Jeu CréerPartie(int idPlateau, int nbJoueurs)
    {
        // On prépare l'objet Jeu avec l'ID du plateau reçu
        var nouveauJeu = new Jeu(idPlateau, nbJoueurs);

        // On l'enregistre en base
        _jeuRepository.Create(nouveauJeu);

        return nouveauJeu;
    }
}