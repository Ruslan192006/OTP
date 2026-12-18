using FitnessClub.Entities;

namespace FitnessClub.Repositories;

public interface IMembershipPlanRepository
{
    IEnumerable<MembershipPlan> ReadMembershipPlans();
    MembershipPlan? ReadMembershipPlanById(int id);
    void CreateMembershipPlan(MembershipPlan item);
    void UpdateMembershipPlan(MembershipPlan item);
    void DeleteMembershipPlan(int id);
}
