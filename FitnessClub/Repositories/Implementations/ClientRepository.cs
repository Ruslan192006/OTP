using FitnessClub.Entities;

namespace FitnessClub.Repositories.Implementations;

public class ClientRepository : IClientRepository
{
    private static readonly List<Client> Clients = new();

    public IEnumerable<Client> ReadClients() => Clients.ToList();

    public Client? ReadClientById(int id) => Clients.FirstOrDefault(client => client.Id == id);

    public void CreateClient(Client item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Clients.Add(item);
    }

    public void UpdateClient(Client item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = Clients.FindIndex(client => client.Id == item.Id);

        if (index >= 0)
        {
            Clients[index] = item;
        }
    }

    public void DeleteClient(int id) => Clients.RemoveAll(client => client.Id == id);
}
