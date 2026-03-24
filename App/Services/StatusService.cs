using App.Data.Repositories;

namespace App.Services;

public class StatusService
{
    private readonly DatabaseRepository _repository = new DatabaseRepository();

    public string GetConnectionStatus()
    {
        bool isConnected = _repository.TestConnection();
        return isConnected ? "Connecté à PostgreSQL" : "Erreur de connexion";
    }
}