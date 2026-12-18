using FitnessClub.Entities;

namespace FitnessClub.Repositories;

public interface IAttendanceRepository
{
    IEnumerable<Attendance> ReadAttendances();
    void CreateAttendance(Attendance item);
    void UpdateAttendance(Attendance item);
    void DeleteAttendance(int id);
}
