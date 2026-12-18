using FitnessClub.Entities;

namespace FitnessClub.Repositories.Implementations;

public class AttendanceRepository : IAttendanceRepository
{
    private static readonly List<Attendance> Attendances = new();

    public IEnumerable<Attendance> ReadAttendances() => Attendances.ToList();

    public void CreateAttendance(Attendance item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Attendances.Add(item);
    }

    public void DeleteAttendance(int id) => Attendances.RemoveAll(attendance => attendance.Id == id);
}
