using FitnessClub.Entities;

namespace FitnessClub.Repositories.Implementations;

public class GroupSessionRepository : IGroupSessionRepository
{
    private static readonly List<GroupSession> GroupSessions = new();

    public IEnumerable<GroupSession> ReadGroupSessions() => GroupSessions.ToList();

    public void CreateGroupSession(GroupSession item)
    {
        ArgumentNullException.ThrowIfNull(item);
        GroupSessions.Add(item);
    }

    public void DeleteGroupSession(int id) => GroupSessions.RemoveAll(groupSession => groupSession.Id == id);
}
