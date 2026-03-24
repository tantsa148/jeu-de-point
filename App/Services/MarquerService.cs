using App.Models;
using App.Data.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace App.Services;

public class MarquerService
{
    private readonly MarquerRepository _marquerRepository = new MarquerRepository();
    private readonly PointRepository _pointRepository = new PointRepository();

    public void VerifierEtEnregistrerAlignement(PointJoueur dernierPoint)
    {
        // 1. Récupérer tous les points du joueur
        var tousLesPoints = _pointRepository.GetByJeu(dernierPoint.IdJeux);
        var pointsJoueur = tousLesPoints.Where(p => p.Joueur == dernierPoint.Joueur).ToList();

        // 2. Récupérer tous les points DÉJÀ MARQUÉS dans des lignes existantes
        var marquagesExistants = _marquerRepository.GetByJeu(dernierPoint.IdJeux);
        
        // On crée une liste de coordonnées (X,Y) déjà utilisées
        var pointsUtilises = new HashSet<(int, int)>();
        foreach (var m in marquagesExistants)
        {
            pointsUtilises.Add((m.X1, m.Y1));
            pointsUtilises.Add((m.X2, m.Y2));
            pointsUtilises.Add((m.X3, m.Y3));
            pointsUtilises.Add((m.X4, m.Y4));
            pointsUtilises.Add((m.X5, m.Y5));
        }

        // 3. Axes de recherche
        int[][] directions = new int[][] {
            new int[] { 1, 0 }, new int[] { 0, 1 }, 
            new int[] { 1, 1 }, new int[] { 1, -1 }
        };

        foreach (var dir in directions)
        {
            // On passe la liste des points utilisés à la fonction de recherche
            var alignement = TrouverAlignement(dernierPoint, dir[0], dir[1], pointsJoueur, pointsUtilises);
            
            if (alignement != null && alignement.Count == 5)
            {
                int[] x = alignement.Select(p => p.X).ToArray();
                int[] y = alignement.Select(p => p.Y).ToArray();
                
                var marquage = new Marquer(dernierPoint.IdJeux, dernierPoint.Joueur, x, y);
                _marquerRepository.Create(marquage);
            }
        }
    }

    private List<PointJoueur> TrouverAlignement(PointJoueur centre, int dx, int dy, List<PointJoueur> points, HashSet<(int, int)> interdits)
    {
        // Le dernier point posé est forcément utilisable, on commence par lui
        List<PointJoueur> alignement = new List<PointJoueur> { centre };

        alignement.AddRange(ScannerDirection(centre, dx, dy, points, interdits));
        alignement.AddRange(ScannerDirection(centre, -dx, -dy, points, interdits));

        return alignement.Count >= 5 ? alignement.Take(5).ToList() : null;
    }

    private List<PointJoueur> ScannerDirection(PointJoueur depart, int dx, int dy, List<PointJoueur> points, HashSet<(int, int)> interdits)
    {
        List<PointJoueur> trouves = new List<PointJoueur>();
        int x = depart.X + dx;
        int y = depart.Y + dy;

        for (int i = 0; i < 4; i++)
        {
            // CONDITION : Le point doit exister ET ne pas être dans la liste des points interdits
            var p = points.FirstOrDefault(p => p.X == x && p.Y == y);
            if (p != null && !interdits.Contains((p.X, p.Y)))
            {
                trouves.Add(p);
                x += dx;
                y += dy;
            }
            else break;
        }
        return trouves;
    }
}