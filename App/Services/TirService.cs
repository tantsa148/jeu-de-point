using App.Models;
using App.Data.Repositories;
using System;
using System.Linq;

namespace App.Services;

public class TirService
{
    private readonly TirRepository _tirRepository = new TirRepository();
    private readonly PointRepository _pointRepository = new PointRepository();
    private readonly MarquerRepository _marquerRepository = new MarquerRepository();

    public void EffectuerTir(int x, int y, int joueur, JeuDetails jeu)
    {
        // 1. Enregistrement du tir (tentative brute)
        var nouveauTir = new Tir(x, y, joueur, jeu.IdJeu);
        _tirRepository.Create(nouveauTir);

        // 2. LOGIQUE MÉTIER : Règle de trois pour l'horizontal
        // Formule : (X_cliqué * 9) / (Largeur_Grille - 1)
        // On utilise la division entière en C# pour ignorer la virgule
        // Règle de trois toujours : x_touch (0-9) → x_grid = partie entière (x * (Largeur-1)) / 9
        int xCalcule = (x * (jeu.Largeur - 1)) / 9;

        // On utilise maintenant 'xCalcule' pour la suite de la logique de destruction
        
        // 3. VÉRIFICATION : Le point calculé est-il protégé par une ligne ?
        var marquages = _marquerRepository.GetByJeu(jeu.IdJeu);
        bool estProtege = marquages.Any(m => 
            EstPointDansAlignement(xCalcule, y, m));

        if (estProtege)
        {
            // On ne lève pas forcément une exception pour ne pas bloquer le tour, 
            // on informe juste que le tir a échoué (raté car protégé)
            return; 
        }

        // 4. DESTRUCTION : Supprimer le point s'il existe aux coordonnées calculées
        var pointsExistants = _pointRepository.GetByJeu(jeu.IdJeu);
        var pointATouche = pointsExistants.FirstOrDefault(p => p.X == xCalcule && p.Y == y);

        if (pointATouche != null)
        {
            // Appeler votre méthode de suppression en base
            _pointRepository.Delete(pointATouche.IdPoint);
        }
    }

    private bool EstPointDansAlignement(int x, int y, Marquer m)
    {
        return (m.X1 == x && m.Y1 == y) || (m.X2 == x && m.Y2 == y) ||
               (m.X3 == x && m.Y3 == y) || (m.X4 == x && m.Y4 == y) ||
               (m.X5 == x && m.Y5 == y);
    }
}