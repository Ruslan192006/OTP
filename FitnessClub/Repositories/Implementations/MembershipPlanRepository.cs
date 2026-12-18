using FitnessClub.Entities;

namespace FitnessClub.Repositories.Implementations;

public class MembershipPlanRepository : IMembershipPlanRepository
{
    private static readonly List<MembershipPlan> MembershipPlans = new();

    public IEnumerable<MembershipPlan> ReadMembershipPlans() => MembershipPlans.ToList();

    public MembershipPlan? ReadMembershipPlanById(int id) => MembershipPlans.FirstOrDefault(membershipPlan => membershipPlan.Id == id);

    public void CreateMembershipPlan(MembershipPlan item)
    {
        ArgumentNullException.ThrowIfNull(item);
        MembershipPlans.Add(item);
    }

    public void UpdateMembershipPlan(MembershipPlan item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = MembershipPlans.FindIndex(membershipPlan => membershipPlan.Id == item.Id);

        if (index >= 0)
        {
            MembershipPlans[index] = item;
        }
    }

    public void DeleteMembershipPlan(int id) => MembershipPlans.RemoveAll(membershipPlan => membershipPlan.Id == id);
}
