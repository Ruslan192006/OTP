using FitnessClub.Entities;

namespace FitnessClub.Repositories;

public interface IClientRepository
{
    IEnumerable<Client> ReadClients();
    Client? ReadClientById(int id);
    void CreateClient(Client item);
    void UpdateClient(Client item);
    void DeleteClient(int id);
}
