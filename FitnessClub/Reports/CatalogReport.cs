using System.Globalization;
using FitnessClub.Entities.Enums;
using FitnessClub.Repositories;

namespace FitnessClub.Reports;

[Flags]
public enum Catalogs
{
    None = 0,
    Clients = 1,
    Trainers = 2,
    MembershipPlans = 4
}

public sealed class CatalogReport(
    IClientRepository clients, ITrainerRepository trainers, IMembershipPlanRepository plans)
{
    public void Write(Stream output, Catalogs selected)
    {
        var builder = new WordBuilder();
        builder.AddHeading("Справочники фитнес-клуба");
        builder.AddText($"Дата формирования: {DateTime.Today:dd.MM.yyyy}");

        if (selected.HasFlag(Catalogs.Clients))
            AddCatalog(builder, "Клиенты", ["ID", "ФИО", "Телефон", "Электронная почта"],
                [650, 3300, 1700, 3350],
                clients.ReadClients().Select(client =>
                    new[] { client.Id.ToString(), client.FullName, client.Phone, client.Email }));

        if (selected.HasFlag(Catalogs.Trainers))
            AddCatalog(builder, "Тренеры", ["ID", "ФИО", "Специализация", "Телефон"],
                [650, 3500, 2900, 1950],
                trainers.ReadTrainers().Select(trainer =>
                    new[] { trainer.Id.ToString(), trainer.FullName, trainer.Specialization, trainer.Phone }));

        if (selected.HasFlag(Catalogs.MembershipPlans))
            AddCatalog(builder, "Виды абонементов", ["ID", "Название", "Срок действия", "Цена, руб."],
                [650, 4350, 2350, 1650],
                plans.ReadMembershipPlans().Select(plan => new[]
                {
                    plan.Id.ToString(), plan.Name, DurationLabel(plan.Duration),
                    plan.Price.ToString("N2", CultureInfo.GetCultureInfo("ru-RU"))
                }));

        builder.Save(output);
    }

    private static void AddCatalog(WordBuilder builder, string title, string[] headers,
        int[] widths, IEnumerable<string[]> records)
    {
        var rows = records.Prepend(headers).ToList();
        builder.AddHeading(title, level: 2);
        builder.AddTable(rows, widths);
        if (rows.Count == 1)
            builder.AddText("В справочнике нет записей.");
    }

    private static string DurationLabel(MembershipDuration duration) => duration switch
    {
        MembershipDuration.SingleVisit => "Разовое посещение",
        MembershipDuration.Monthly => "Месяц",
        MembershipDuration.Annual => "Год",
        _ => duration.ToString()
    };
}
