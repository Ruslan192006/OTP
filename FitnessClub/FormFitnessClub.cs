using FitnessClub.Forms;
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
        IAttendanceRepository attendances)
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
                () => FitnessEditors.AddClient(_clients))).Name = "clientsMenuItem";

        catalogsMenuItem.DropDownItems.Add(
            "Тренеры",
            null,
            (_, _) => ShowList(
                "Тренеры",
                _trainers.ReadTrainers,
                () => FitnessEditors.AddTrainer(_trainers))).Name = "trainersMenuItem";

        catalogsMenuItem.DropDownItems.Add(
            "Виды абонементов",
            null,
            (_, _) => ShowList(
                "Виды абонементов",
                _plans.ReadMembershipPlans,
                () => FitnessEditors.AddMembershipPlan(_plans))).Name = "membershipPlansMenuItem";

        var operationsMenuItem = new ToolStripMenuItem("Операции") { Name = "operationsMenuItem" };

        operationsMenuItem.DropDownItems.Add(
            "Абонементы клиентов",
            null,
            (_, _) => ShowList(
                "Абонементы клиентов",
                _subscriptions.ReadSubscriptions,
                () => FitnessEditors.AddSubscription(_subscriptions, _clients, _plans))).Name = "subscriptionsMenuItem";

        operationsMenuItem.DropDownItems.Add(
            "Групповые занятия",
            null,
            (_, _) => ShowList(
                "Групповые занятия",
                _sessions.ReadGroupSessions,
                () => FitnessEditors.AddGroupSession(_sessions, _trainers))).Name = "groupSessionsMenuItem";

        operationsMenuItem.DropDownItems.Add(
            "Посещения занятий",
            null,
            (_, _) => ShowList(
                "Посещения занятий",
                _attendances.ReadAttendances,
                () => FitnessEditors.AddAttendance(_attendances, _clients, _sessions))).Name = "attendanceMenuItem";

        var reportsMenuItem = new ToolStripMenuItem("Отчёты") { Name = "reportsMenuItem" };

        reportsMenuItem.DropDownItems.Add("Отчёты пока не реализованы").Name = "reportsPlaceholderMenuItem";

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

    private void ShowList<T>(string title, Func<IEnumerable<T>> readEntities, Action addEntity) where T : class
    {
        using var entityListForm = new EntityListForm<T>(title, readEntities, addEntity);
        entityListForm.ShowDialog(this);
    }
}
