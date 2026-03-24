using App.Models;
using App.Data.Repositories;

namespace App.Services;

public class PlateauService
{
    private readonly PlateauRepository _repository = new PlateauRepository();

    public int EnregistrerNouveauPlateau(int largeur, int hauteur)
    {
        var plateau = new Plateau(largeur, hauteur);
        _repository.Create(plateau); 
        return plateau.IdPlateau; // Retourne l'ID généré
    }
}