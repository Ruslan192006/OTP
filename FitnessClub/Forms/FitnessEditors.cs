using System.Text.RegularExpressions;
using FitnessClub.Entities;
using FitnessClub.Entities.Enums;
using FitnessClub.Repositories;

namespace FitnessClub.Forms;

public static class FitnessEditors
{
    private static int GetNextId<T>(IEnumerable<T> items) where T : class =>
        items
            .Select(item => (int)(typeof(T).GetProperty("Id")!.GetValue(item) ?? 0))
            .DefaultIfEmpty(0)
            .Max() + 1;

    private static bool IsValidPhone(string value) =>
        Regex.IsMatch(value, @"^\+?[0-9\s\-\(\)]{10,20}$") && value.Count(char.IsDigit) >= 10;

    private static bool IsValidEmail(string value) => Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    private static bool ShowEditor(
        string title,
        (string Label, string InputName, Control Input)[] fields,
        Func<string?> validate) =>
        new EntityEditorForm(title, fields, validate).ShowDialog() == DialogResult.OK;

    public static void AddClient(IClientRepository clientRepository)
    {
        var clients = clientRepository.ReadClients().ToList();
        var fullNameTextBox = EntityEditorForm.CreateTextBox();
        var phoneTextBox = EntityEditorForm.CreateTextBox(25);
        var emailTextBox = EntityEditorForm.CreateTextBox(120);

        if (ShowEditor(
            "Новый клиент",
            [
                ("ФИО:", nameof(fullNameTextBox), fullNameTextBox),
                ("Телефон:", nameof(phoneTextBox), phoneTextBox),
                ("Электронная почта:", nameof(emailTextBox), emailTextBox)
            ],
            () =>
            {
                if (string.IsNullOrWhiteSpace(fullNameTextBox.Text))
                {
                    return "Укажите ФИО клиента.";
                }

                if (!IsValidPhone(phoneTextBox.Text))
                {
                    return "Введите корректный номер телефона (не менее 10 цифр).";
                }

                if (!IsValidEmail(emailTextBox.Text))
                {
                    return "Введите корректный адрес электронной почты.";
                }

                if (clients.Any(client => client.Email.Equals(emailTextBox.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    return "Клиент с таким адресом электронной почты уже существует.";
                }

                return null;
            }))
        {
            clientRepository.CreateClient(
                Client.CreateEntity(
                    GetNextId(clients),
                    fullNameTextBox.Text.Trim(),
                    phoneTextBox.Text.Trim(),
                    emailTextBox.Text.Trim()));
        }
    }

    public static void AddTrainer(ITrainerRepository trainerRepository)
    {
        var trainers = trainerRepository.ReadTrainers().ToList();
        var fullNameTextBox = EntityEditorForm.CreateTextBox();
        var specializationTextBox = EntityEditorForm.CreateTextBox(100);
        var phoneTextBox = EntityEditorForm.CreateTextBox(25);

        if (ShowEditor(
            "Новый тренер",
            [
                ("ФИО:", nameof(fullNameTextBox), fullNameTextBox),
                ("Специализация:", nameof(specializationTextBox), specializationTextBox),
                ("Телефон:", nameof(phoneTextBox), phoneTextBox)
            ],
            () =>
            {
                if (string.IsNullOrWhiteSpace(fullNameTextBox.Text) || string.IsNullOrWhiteSpace(specializationTextBox.Text))
                {
                    return "Укажите ФИО и специализацию тренера.";
                }

                if (!IsValidPhone(phoneTextBox.Text))
                {
                    return "Введите корректный номер телефона (не менее 10 цифр).";
                }

                return null;
            }))
        {
            trainerRepository.CreateTrainer(
                Trainer.CreateEntity(
                    GetNextId(trainers),
                    fullNameTextBox.Text.Trim(),
                    specializationTextBox.Text.Trim(),
                    phoneTextBox.Text.Trim()));
        }
    }

    public static void AddMembershipPlan(IMembershipPlanRepository membershipPlanRepository)
    {
        var membershipPlans = membershipPlanRepository.ReadMembershipPlans().ToList();
        var planNameTextBox = EntityEditorForm.CreateTextBox(100);
        var durationComboBox = EntityEditorForm.CreateEnumComboBox<MembershipDuration>();
        var priceNumericUpDown = EntityEditorForm.CreateNumericUpDown(0.01m, 1000000m, 2);

        if (ShowEditor(
            "Новый вид абонемента",
            [
                ("Название:", nameof(planNameTextBox), planNameTextBox),
                ("Срок действия:", nameof(durationComboBox), durationComboBox),
                ("Стоимость, руб.:", nameof(priceNumericUpDown), priceNumericUpDown)
            ],
            () =>
            {
                if (string.IsNullOrWhiteSpace(planNameTextBox.Text))
                {
                    return "Укажите название абонемента.";
                }

                if (priceNumericUpDown.Value <= 0)
                {
                    return "Стоимость должна быть больше нуля.";
                }

                return null;
            }))
        {
            membershipPlanRepository.CreateMembershipPlan(
                MembershipPlan.CreateEntity(
                    GetNextId(membershipPlans),
                    planNameTextBox.Text.Trim(),
                    (MembershipDuration)durationComboBox.SelectedItem!,
                    priceNumericUpDown.Value));
        }
    }

    public static void AddSubscription(
        ISubscriptionRepository subscriptionRepository,
        IClientRepository clientRepository,
        IMembershipPlanRepository membershipPlanRepository)
    {
        var clients = clientRepository.ReadClients().ToList();
        var membershipPlans = membershipPlanRepository.ReadMembershipPlans().ToList();

        if (clients.Count == 0 || membershipPlans.Count == 0)
        {
            MessageBox.Show("Сначала добавьте хотя бы одного клиента и один вид абонемента.");
            return;
        }

        var subscriptions = subscriptionRepository.ReadSubscriptions().ToList();
        var clientComboBox = EntityEditorForm.CreateEntityComboBox(clients, nameof(Client.FullName));
        var membershipPlanComboBox = EntityEditorForm.CreateEntityComboBox(membershipPlans, nameof(MembershipPlan.Name));
        var startDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short };

        var endDatePicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Today.AddMonths(1)
        };

        var paidAmountNumericUpDown = EntityEditorForm.CreateNumericUpDown(0, 1000000m, 2);

        if (ShowEditor(
            "Оформление абонемента",
            [
                ("Клиент:", nameof(clientComboBox), clientComboBox),
                ("Вид абонемента:", nameof(membershipPlanComboBox), membershipPlanComboBox),
                ("Дата начала:", nameof(startDatePicker), startDatePicker),
                ("Дата окончания:", nameof(endDatePicker), endDatePicker),
                ("Оплачено, руб.:", nameof(paidAmountNumericUpDown), paidAmountNumericUpDown)
            ],
            () =>
            {
                if (endDatePicker.Value.Date < startDatePicker.Value.Date)
                {
                    return "Дата окончания не может быть раньше даты начала.";
                }

                if (paidAmountNumericUpDown.Value <= 0)
                {
                    return "Укажите сумму оплаты больше нуля.";
                }

                return null;
            }))
        {
            subscriptionRepository.CreateSubscription(
                Subscription.CreateOperation(
                    GetNextId(subscriptions),
                    ((Client)clientComboBox.SelectedItem!).Id,
                    ((MembershipPlan)membershipPlanComboBox.SelectedItem!).Id,
                    startDatePicker.Value.Date,
                    endDatePicker.Value.Date,
                    paidAmountNumericUpDown.Value));
        }
    }

    public static void AddGroupSession(
        IGroupSessionRepository groupSessionRepository,
        ITrainerRepository trainerRepository)
    {
        var trainers = trainerRepository.ReadTrainers().ToList();

        if (trainers.Count == 0)
        {
            MessageBox.Show("Сначала добавьте тренера.");
            return;
        }

        var groupSessions = groupSessionRepository.ReadGroupSessions().ToList();
        var sessionTitleTextBox = EntityEditorForm.CreateTextBox(100);
        var directionComboBox = EntityEditorForm.CreateEnumComboBox<FitnessDirection>();
        var trainerComboBox = EntityEditorForm.CreateEntityComboBox(trainers, nameof(Trainer.FullName));

        var sessionStartPicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            ShowUpDown = true
        };

        var capacityNumericUpDown = EntityEditorForm.CreateNumericUpDown(1, 500);

        if (ShowEditor(
            "Новое групповое занятие",
            [
                ("Название:", nameof(sessionTitleTextBox), sessionTitleTextBox),
                ("Направление:", nameof(directionComboBox), directionComboBox),
                ("Тренер:", nameof(trainerComboBox), trainerComboBox),
                ("Дата и время:", nameof(sessionStartPicker), sessionStartPicker),
                ("Количество мест:", nameof(capacityNumericUpDown), capacityNumericUpDown)
            ],
            () =>
            {
                if (string.IsNullOrWhiteSpace(sessionTitleTextBox.Text))
                {
                    return "Укажите название занятия.";
                }

                if (capacityNumericUpDown.Value < 1)
                {
                    return "Количество мест должно быть не меньше одного.";
                }

                return null;
            }))
        {
            groupSessionRepository.CreateGroupSession(
                GroupSession.CreateOperation(
                    GetNextId(groupSessions),
                    sessionTitleTextBox.Text.Trim(),
                    (FitnessDirection)directionComboBox.SelectedItem!,
                    ((Trainer)trainerComboBox.SelectedItem!).Id,
                    sessionStartPicker.Value,
                    (int)capacityNumericUpDown.Value));
        }
    }

    public static void AddAttendance(
        IAttendanceRepository attendanceRepository,
        IClientRepository clientRepository,
        IGroupSessionRepository groupSessionRepository)
    {
        var clients = clientRepository.ReadClients().ToList();
        var groupSessions = groupSessionRepository.ReadGroupSessions().ToList();

        if (clients.Count == 0 || groupSessions.Count == 0)
        {
            MessageBox.Show("Сначала добавьте клиента и групповое занятие.");
            return;
        }

        var attendanceRecords = attendanceRepository.ReadAttendances().ToList();
        var clientComboBox = EntityEditorForm.CreateEntityComboBox(clients, nameof(Client.FullName));
        var groupSessionComboBox = EntityEditorForm.CreateEntityComboBox(groupSessions, nameof(GroupSession.Title));

        var visitDatePicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            ShowUpDown = true
        };

        if (ShowEditor(
            "Добавление посещения",
            [
                ("Клиент:", nameof(clientComboBox), clientComboBox),
                ("Групповое занятие:", nameof(groupSessionComboBox), groupSessionComboBox),
                ("Дата посещения:", nameof(visitDatePicker), visitDatePicker)
            ],
            () =>
            {
                var selectedSession = (GroupSession)groupSessionComboBox.SelectedItem!;
                var registeredCount = attendanceRecords.Count(attendance => attendance.GroupSessionId == selectedSession.Id);
                if (registeredCount >= selectedSession.Capacity)
                {
                    return "На выбранное занятие больше нет свободных мест.";
                }

                if (attendanceRecords.Any(attendance =>
                        attendance.ClientId == ((Client)clientComboBox.SelectedItem!).Id &&
                        attendance.GroupSessionId == selectedSession.Id))
                {
                    return "Это посещение уже зарегистрировано.";
                }

                return null;
            }))
        {
            attendanceRepository.CreateAttendance(
                Attendance.CreateLink(
                    GetNextId(attendanceRecords),
                    ((Client)clientComboBox.SelectedItem!).Id,
                    ((GroupSession)groupSessionComboBox.SelectedItem!).Id,
                    visitDatePicker.Value));
        }
    }
}
