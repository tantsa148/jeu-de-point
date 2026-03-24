using App.Models;
using App.Services;
using System;
using System.Collections.Generic;

namespace App.Controllers;

public class PointController
{
    private readonly PointService _pointService = new PointService();
    private readonly MarquerService _marquerService = new MarquerService();

    /// <summary>
    /// Gère la logique lorsqu'un utilisateur clique sur une intersection de la grille.
    /// </summary>
    public void JouerCoup(int x, int y, JeuDetails jeu)
    {
        // Check turn state
        if (!jeu.IsPlacementMode)
            throw new Exception("Mode placement non activé. Choisissez d'abord votre action.");

        // Use current joueur state for this placement
        int prochainJoueur = jeu.CurrentJoueur;

        // 1. (old count for validation optional)
        var pointsExistants = _pointService.RecupererPoints(jeu.IdJeu);

        // 2. Création de l'objet Point
        var nouveauPoint = new PointJoueur(x, y, prochainJoueur, jeu.IdJeu);

        try 
        {
            // 3. Tentative d'enregistrement via le Service
            _pointService.EnregistrerPoint(nouveauPoint, jeu);

            // 4. Vérification d'un alignement de 5 points
            _marquerService.VerifierEtEnregistrerAlignement(nouveauPoint);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}