using FitnessClub.Data;
using FitnessClub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Repositories.Implementations;

public class SubscriptionRepository(DataContext context, ILogger<SubscriptionRepository> logger) : ISubscriptionRepository
{
    public IEnumerable<Subscription> ReadSubscriptions()
    {
        logger.LogInformation("Чтение абонементов клиентов");
        var subscriptionRecords = context.Subscriptions.AsNoTracking().OrderBy(entity => entity.Id).ToList();
        logger.LogInformation("Получено абонементов: {Count}", subscriptionRecords.Count);
        return subscriptionRecords;
    }

    public void CreateSubscription(Subscription item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Оформление абонемента клиенту {ClientId}", item.ClientId);
        context.Subscriptions.Add(item);
        context.SaveChanges();
        logger.LogInformation("Абонемент создан Id={Id}", item.Id);
    }

    public void UpdateSubscription(Subscription item)
    {
        ArgumentNullException.ThrowIfNull(item);
        logger.LogInformation("Обновление абонемента {Id}", item.Id);
        var existingSubscription = context.Subscriptions.Find(item.Id);
        if (existingSubscription is null)
        {
            throw new InvalidOperationException("Запись для изменения не найдена.");
        }
        context.Entry(existingSubscription).CurrentValues.SetValues(item);
        context.SaveChanges();
        logger.LogInformation("Запись обновлена. Id={Id}", item.Id);
    }

    public void DeleteSubscription(int id)
    {
        logger.LogInformation("Удаление абонемента {Id}", id);
        var item = context.Subscriptions.Find(id);
        if (item is null)
        {
            logger.LogWarning("Абонемент {Id} не найден", id);
            return;
        }
        context.Subscriptions.Remove(item);
        context.SaveChanges();
    }
}
