using FitnessClub.Forms;
using FitnessClub.Reports;
using FitnessClub.Repositories;

namespace FitnessClub;

public class FormFitnessClub : Form
{
    private readonly IClientRepository _clients;
    private readonly ITrainerRepository _trainers;
    private readonly IMembershipPlanRepository _plans;
    private readonly ISubscriptionRepository _subscriptions;
    private readonly IGroupSessionRepository _sessions;
    private readonly IAttendanceRepository _attendances;

    public FormFitnessClub(
        IClientRepository clients,
        ITrainerRepository trainers,
        IMembershipPlanRepository plans,
        ISubscriptionRepository subscriptions,
        IGroupSessionRepository sessions,
        IAttendanceRepository attendances,
        CatalogReport catalogReport,
        ClientOperationsReport operationsReport,
        AttendanceReport attendanceReport)
    {
        _clients = clients ?? throw new ArgumentNullException(nameof(clients));
        _trainers = trainers ?? throw new ArgumentNullException(nameof(trainers));
        _plans = plans ?? throw new ArgumentNullException(nameof(plans));
        _subscriptions = subscriptions ?? throw new ArgumentNullException(nameof(subscriptions));
        _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
        _attendances = attendances ?? throw new ArgumentNullException(nameof(attendances));

        Name = nameof(FormFitnessClub);
        Text = "Фитнес-клуб — учёт работы";
        Width = 950;
        Height = 620;
        StartPosition = FormStartPosition.CenterScreen;

        var mainMenu = new MenuStrip { Name = "mainMenu" };

        var catalogsMenuItem = new ToolStripMenuItem("Справочники") { Name = "catalogsMenuItem" };

        catalogsMenuItem.DropDownItems.Add(
            "Клиенты",
            null,
            (_, _) => ShowList(
                "Клиенты",
                _clients.ReadClients,
                () => FitnessEditors.AddClient(_clients),
                client => FitnessEditors.EditClient(_clients, client),
                client => _clients.DeleteClient(client.Id))).Name = "clientsMenuItem";

        catalogsMenuItem.DropDownItems.Add(
            "Тренеры",
            null,
            (_, _) => ShowList(
                "Тренеры",
                _trainers.ReadTrainers,
                () => FitnessEditors.AddTrainer(_trainers),
                trainer => FitnessEditors.EditTrainer(_trainers, trainer),
                trainer => _trainers.DeleteTrainer(trainer.Id))).Name = "trainersMenuItem";

        catalogsMenuItem.DropDownItems.Add(
            "Виды абонементов",
            null,
            (_, _) => ShowList(
                "Виды абонементов",
                _plans.ReadMembershipPlans,
                () => FitnessEditors.AddMembershipPlan(_plans),
                membershipPlan => FitnessEditors.EditMembershipPlan(_plans, membershipPlan),
                membershipPlan => _plans.DeleteMembershipPlan(membershipPlan.Id))).Name = "membershipPlansMenuItem";

        var operationsMenuItem = new ToolStripMenuItem("Операции") { Name = "operationsMenuItem" };

        operationsMenuItem.DropDownItems.Add(
            "Абонементы клиентов",
            null,
            (_, _) => ShowList(
                "Абонементы клиентов",
                _subscriptions.ReadSubscriptions,
                () => FitnessEditors.AddSubscription(_subscriptions, _clients, _plans),
                subscription => FitnessEditors.EditSubscription(_subscriptions, _clients, _plans, subscription),
                subscription => _subscriptions.DeleteSubscription(subscription.Id))).Name = "subscriptionsMenuItem";

        operationsMenuItem.DropDownItems.Add(
            "Групповые занятия",
            null,
            (_, _) => ShowList(
                "Групповые занятия",
                _sessions.ReadGroupSessions,
                () => FitnessEditors.AddGroupSession(_sessions, _trainers),
                groupSession => FitnessEditors.EditGroupSession(_sessions, _trainers, _attendances, groupSession),
                groupSession => _sessions.DeleteGroupSession(groupSession.Id))).Name = "groupSessionsMenuItem";

        operationsMenuItem.DropDownItems.Add(
            "Посещения занятий",
            null,
            (_, _) => ShowList(
                "Посещения занятий",
                _attendances.ReadAttendances,
                () => FitnessEditors.AddAttendance(_attendances, _clients, _sessions),
                attendance => FitnessEditors.EditAttendance(_attendances, _clients, _sessions, attendance),
                attendance => _attendances.DeleteAttendance(attendance.Id))).Name = "attendanceMenuItem";

        var reportsMenuItem = new ToolStripMenuItem("Отчёты") { Name = "reportsMenuItem" };

        reportsMenuItem.DropDownItems.Add("Справочники в Word…", null,
            (_, _) => ShowReport(ReportForm.ForCatalogs(catalogReport))).Name = "catalogReportMenuItem";
        reportsMenuItem.DropDownItems.Add("Операции по клиентам в Excel…", null,
            (_, _) => ShowReport(ReportForm.ForOperations(operationsReport, _plans, _sessions))).Name = "operationsReportMenuItem";
        reportsMenuItem.DropDownItems.Add("Диаграмма посещений в PDF…", null,
            (_, _) => ShowReport(ReportForm.ForAttendance(attendanceReport))).Name = "attendanceReportMenuItem";
        mainMenu.Items.AddRange([catalogsMenuItem, operationsMenuItem, reportsMenuItem]);
        MainMenuStrip = mainMenu;
        Controls.Add(mainMenu);
        Controls.Add(new Label
        {
            Name = "clubTitleLabel",
            Text = "Система учёта работы фитнес-клуба",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        });
    }

    private void ShowReport(ReportForm reportForm)
    {
        using (reportForm)
            reportForm.ShowDialog(this);
    }

    private void ShowList<T>(
        string title,
        Func<IEnumerable<T>> readEntities,
        Action addEntity,
        Action<T> edit,
        Action<T> delete) where T : class
    {
        using var entityListForm = new EntityListForm<T>(title, readEntities, addEntity, edit, delete);
        entityListForm.ShowDialog(this);
    }
}
