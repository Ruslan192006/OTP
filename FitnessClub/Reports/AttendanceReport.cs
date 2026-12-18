using FitnessClub.Entities.Enums;
using FitnessClub.Repositories;

namespace FitnessClub.Reports;

public sealed class AttendanceReport(IAttendanceRepository attendances, IGroupSessionRepository sessions)
{
    public void Write(Stream output, DateTime date)
    {
        var directions = sessions.ReadGroupSessions()
            .ToDictionary(session => session.Id, session => DirectionLabel(session.Direction));
        var slices = attendances.ReadAttendances()
            .Where(item => item.VisitDate.Date == date.Date)
            .GroupBy(item => directions.GetValueOrDefault(item.GroupSessionId, "Прочее"))
            .Select(group => (Label: group.Key, Count: group.Count()))
            .OrderByDescending(slice => slice.Count)
            .ThenBy(slice => slice.Label)
            .ToList();

        var builder = new PdfBuilder();
        builder.AddHeading("Посещения по направлениям");
        builder.AddText($"Дата: {date:dd.MM.yyyy}");
        builder.AddText($"Всего посещений: {slices.Sum(slice => slice.Count)}");
        builder.AddPieChart(slices);
        builder.Save(output);
    }

    private static string DirectionLabel(FitnessDirection direction) => direction switch
    {
        FitnessDirection.Yoga => "Йога",
        FitnessDirection.Pilates => "Пилатес",
        FitnessDirection.Gym => "Тренажёрный зал",
        _ => "Прочее"
    };
}
