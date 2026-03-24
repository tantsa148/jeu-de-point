using App.Models;
using App.Data.Repositories;

namespace App.Services;

public class PointService
{
    private readonly PointRepository _repository = new PointRepository();

    public void EnregistrerPoint(PointJoueur point, JeuDetails jeu)
    {
        // 1. Vérification des limites de la grille
        // Les coordonnées vont de 0 à (Nombre de lignes - 1)
        if (point.X < 0 || point.X >= jeu.Largeur || point.Y < 0 || point.Y >= jeu.Hauteur)
        {
            throw new Exception("Le point est en dehors des limites du plateau.");
        }

        // 2. Vérification si le point est déjà occupé
        var pointsExistants = _repository.GetByJeu(jeu.IdJeu);
        if (pointsExistants.Any(p => p.X == point.X && p.Y == point.Y))
        {
            throw new Exception("Cette intersection est déjà occupée.");
        }

        // 3. Insertion en base de données
        _repository.Create(point);
    }

    public List<PointJoueur> RecupererPoints(int idJeu)
    {
        return _repository.GetByJeu(idJeu);
    }
}