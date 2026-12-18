using FitnessClub.Repositories;

namespace FitnessClub.Reports;

public sealed class ClientOperationsReport(
    IClientRepository clients, ISubscriptionRepository subscriptions, IAttendanceRepository attendances,
    IMembershipPlanRepository plans, IGroupSessionRepository sessions)
{
    public void Write(Stream output, DateTime from, DateTime to, int? membershipPlanId = null,
        int? groupSessionId = null)
    {
        from = from.Date;
        to = to.Date;
        if (from > to)
            throw new ArgumentException("Дата начала периода позже даты окончания.");

        var clientNames = clients.ReadClients().ToDictionary(client => client.Id, client => client.FullName);
        var planNames = plans.ReadMembershipPlans().ToDictionary(plan => plan.Id, plan => plan.Name);
        if (membershipPlanId is int planId && !planNames.ContainsKey(planId))
            throw new InvalidOperationException("Выбранный вид абонемента больше не существует.");

        var groupSessions = sessions.ReadGroupSessions().ToDictionary(session => session.Id);
        if (groupSessionId is int sessionId && !groupSessions.ContainsKey(sessionId))
            throw new InvalidOperationException("Выбранное групповое занятие больше не существует.");

        var selectedSubscriptions = subscriptions.ReadSubscriptions()
            .Where(item => membershipPlanId is null || item.MembershipPlanId == membershipPlanId)
            .ToList();
        var activeSubscriptionsByClient = selectedSubscriptions
            .Where(item => item.StartDate.Date <= to && item.EndDate.Date >= from)
            .ToLookup(item => item.ClientId);
        var subscriptionRows = selectedSubscriptions
            .Where(item => groupSessionId is null && item.StartDate.Date >= from && item.StartDate.Date <= to)
            .Select(item => new Operation(item.StartDate.Date, item.ClientId,
                planNames.GetValueOrDefault(item.MembershipPlanId, $"Тариф №{item.MembershipPlanId}"),
                null, null));
        var attendanceRows = attendances.ReadAttendances()
            .Where(item => item.VisitDate.Date >= from && item.VisitDate.Date <= to)
            .Where(item => groupSessionId is null || item.GroupSessionId == groupSessionId)
            .Where(item => membershipPlanId is null || activeSubscriptionsByClient[item.ClientId]
                .Any(subscription => subscription.StartDate.Date <= item.VisitDate.Date
                    && subscription.EndDate.Date >= item.VisitDate.Date))
            .GroupBy(item => item.ClientId)
            .Select(group => new Operation(
                group.Min(item => item.VisitDate).Date, group.Key, null,
                string.Join(", ", group
                    .Select(item => groupSessions.GetValueOrDefault(item.GroupSessionId)?.Title
                        ?? $"Занятие №{item.GroupSessionId}")
                    .Distinct().OrderBy(title => title)),
                group.Count(), group.Max(item => item.VisitDate).Date));
        var operations = subscriptionRows.Concat(attendanceRows)
            .OrderBy(item => item.Date)
            .ThenBy(item => item.ClientId)
            .ToList();
        var rows = operations.Select(item => new object?[]
        {
            item.LastVisitDate is DateTime last && last != item.Date
                ? (object)$"{item.Date:dd.MM.yyyy} — {last:dd.MM.yyyy}" : item.Date,
            item.ClientId, clientNames.GetValueOrDefault(item.ClientId, $"Клиент №{item.ClientId}"),
            item.Plan, item.Session, item.VisitCount
        }).ToList();

        var builder = new ExcelBuilder();
        builder.AddHeading("Операции по клиентам фитнес-клуба");
        builder.AddText($"Период с {from:dd.MM.yyyy} по {to:dd.MM.yyyy} включительно");
        if (groupSessionId is int selectedSessionId)
        {
            var session = groupSessions[selectedSessionId];
            builder.AddText($"Занятие: {session.Title} — {session.StartsAt:dd.MM.yyyy HH:mm} (№{session.Id})");
            builder.AddText("В отчёте учитываются только посещения выбранного занятия.");
        }
        else
        {
            builder.AddText("Абонементы отобраны по дате начала, посещения — по дате посещения.");
        }
        if (membershipPlanId is int selectedId)
        {
            builder.AddText($"Вид абонемента: {planNames[selectedId]} (№{selectedId})");
            builder.AddText("Учитываются посещения клиентов с действующим абонементом этого вида на дату посещения.");
        }
        builder.AddText("Посещения за выбранный период суммируются по каждому клиенту.");
        builder.AddTable(
            ["Дата операции", "ID клиента", "Клиент", "Вид абонемента", "Занятие", "Посещения"],
            rows,
            ["Итого", null, null, $"Абонементов: {operations.Count(item => item.Plan is not null)}",
                null, operations.Sum(item => item.VisitCount ?? 0)]);
        builder.Save(output);
    }

    private sealed record Operation(DateTime Date, int ClientId, string? Plan, string? Session,
        int? VisitCount, DateTime? LastVisitDate = null);
}
