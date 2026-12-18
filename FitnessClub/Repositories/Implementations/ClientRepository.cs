using FitnessClub.Data;
using FitnessClub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

public class ClientRepository(DataContext context, ILogger<ClientRepository> logger) : IClientRepository
{
    public IEnumerable<Client> ReadClients()
    {
        logger.LogInformation("Чтение списка клиентов");
        var clientRecords = context.Clients.AsNoTracking().OrderBy(entity => entity.Id).ToList();
        logger.LogInformation("Получено клиентов: {Count}", clientRecords.Count);
        return clientRecords;
    }

    public Client? ReadClientById(int id)
    {
        logger.LogInformation("Поиск клиента {ClientId}", id);
        return context.Clients.AsNoTracking().FirstOrDefault(entity => entity.Id == id);
    }

    public void CreateClient(Client item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Создание клиента: {Email}", item.Email);
        context.Clients.Add(item);
        context.SaveChanges();
        logger.LogInformation("Клиент создан. Id={ClientId}", item.Id);
    }

    public void UpdateClient(Client item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Обновление клиента {ClientId}", item.Id);
        var existingClient = context.Clients.Find(item.Id);
        if (existingClient is null)
        {
            throw new InvalidOperationException("Запись для изменения не найдена.");
        }
        context.Entry(existingClient).CurrentValues.SetValues(item);
        context.SaveChanges();
        logger.LogInformation("Запись обновлена. Id={Id}", item.Id);
    }

    public void DeleteClient(int id)
    {
        logger.LogInformation("Удаление клиента {ClientId}", id);
        var item = context.Clients.Find(id);
        if (item is null)
        {
            logger.LogWarning("Клиент {ClientId} не найден", id);
            return;
        }
        context.Clients.Remove(item);
        context.SaveChanges();
        logger.LogInformation("Клиент удалён {ClientId}", id);
    }
}
