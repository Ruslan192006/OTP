using FitnessClub.Entities;

namespace FitnessClub.Repositories;

public interface ISubscriptionRepository
{
    IEnumerable<Subscription> ReadSubscriptions();
    void CreateSubscription(Subscription item);
    void UpdateSubscription(Subscription item);
    void DeleteSubscription(int id);
}
