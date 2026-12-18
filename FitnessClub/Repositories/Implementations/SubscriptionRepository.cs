using FitnessClub.Entities;

namespace FitnessClub.Repositories.Implementations;

public class SubscriptionRepository : ISubscriptionRepository
{
    private static readonly List<Subscription> Subscriptions = new();

    public IEnumerable<Subscription> ReadSubscriptions() => Subscriptions.ToList();

    public void CreateSubscription(Subscription item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Subscriptions.Add(item);
    }

    public void DeleteSubscription(int id) => Subscriptions.RemoveAll(subscription => subscription.Id == id);
}
