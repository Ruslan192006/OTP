namespace FitnessClub.Entities;

public class Subscription
{
    public int Id { get; private set; }
    public int ClientId { get; private set; }
    public int MembershipPlanId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public decimal PaidAmount { get; private set; }

    public static Subscription CreateOperation(
        int id,
        int clientId,
        int membershipPlanId,
        DateTime startDate,
        DateTime endDate,
        decimal paidAmount) =>
        new()
        {
            Id = id,
            ClientId = clientId,
            MembershipPlanId = membershipPlanId,
            StartDate = startDate,
            EndDate = endDate,
            PaidAmount = paidAmount
        };
}
