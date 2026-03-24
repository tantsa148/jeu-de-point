using App.Models;
using App.Data.Repositories;
using System.Collections.Generic;

namespace App.Services;

public class JeuDetailsService
{
    private readonly JeuDetailsRepository _repository = new JeuDetailsRepository();

    public List<JeuDetails> RecupererHistoriqueJeux()
    {
        return _repository.GetAll();
    }
    public JeuDetails RecupererUnJeu(int idJeu)
    {
        var jeu = _repository.GetById(idJeu);
        
        if (jeu == null)
            throw new Exception($"Le jeu avec l'ID {idJeu} est introuvable dans la base de données.");
            
        return jeu;
    }
}