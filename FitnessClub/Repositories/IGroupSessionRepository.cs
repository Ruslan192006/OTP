using FitnessClub.Entities;

namespace FitnessClub.Repositories;

public interface IGroupSessionRepository
{
    IEnumerable<GroupSession> ReadGroupSessions();
    void CreateGroupSession(GroupSession item);
    void UpdateGroupSession(GroupSession item);
    void DeleteGroupSession(int id);
}
