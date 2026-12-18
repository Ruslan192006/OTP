using System.Text.RegularExpressions;
using FitnessClub.Entities;
using FitnessClub.Entities.Enums;
using FitnessClub.Repositories;

namespace FitnessClub.Forms;

public static class FitnessEditors
{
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

                if (clients.Any(candidate =>
                    candidate.Email.Equals(emailTextBox.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    return "Клиент с таким адресом электронной почты уже существует.";
                }

                return null;
            }))
        {
            clientRepository.CreateClient(
                Client.CreateEntity(
                    0,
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
                    0,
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
                    0,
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
                    0,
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
                    0,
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
                var registeredCount = attendanceRecords.Count(candidate =>
                    candidate.GroupSessionId == selectedSession.Id);
                if (registeredCount >= selectedSession.Capacity)
                {
                    return "На выбранное занятие больше нет свободных мест.";
                }

                if (attendanceRecords.Any(candidate =>
                    candidate.ClientId == ((Client)clientComboBox.SelectedItem!).Id &&
                    candidate.GroupSessionId == selectedSession.Id))
                {
                    return "Это посещение уже зарегистрировано.";
                }

                return null;
            }))
        {
            attendanceRepository.CreateAttendance(
                Attendance.CreateLink(
                    0,
                    ((Client)clientComboBox.SelectedItem!).Id,
                    ((GroupSession)groupSessionComboBox.SelectedItem!).Id,
                    visitDatePicker.Value));
        }
    }
    public static void EditClient(IClientRepository clientRepository, Client currentClient)
    {
        var clients = clientRepository.ReadClients().ToList();
        var fullNameTextBox = EntityEditorForm.CreateTextBox();
        fullNameTextBox.Text = currentClient.FullName;
        var phoneTextBox = EntityEditorForm.CreateTextBox(25);
        phoneTextBox.Text = currentClient.Phone;
        var emailTextBox = EntityEditorForm.CreateTextBox(120);
        emailTextBox.Text = currentClient.Email;

        if (ShowEditor(
            "Изменение клиента",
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

                if (clients.Any(candidate =>
                    candidate.Id != currentClient.Id &&
                    candidate.Email.Equals(emailTextBox.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    return "Клиент с таким адресом электронной почты уже существует.";
                }

                return null;
            }))
        {
            clientRepository.UpdateClient(
                Client.CreateEntity(
                    currentClient.Id,
                    fullNameTextBox.Text.Trim(),
                    phoneTextBox.Text.Trim(),
                    emailTextBox.Text.Trim()));
        }
    }

    public static void EditTrainer(
        ITrainerRepository trainerRepository,
        Trainer currentTrainer)
    {
        var fullNameTextBox = EntityEditorForm.CreateTextBox();
        fullNameTextBox.Text = currentTrainer.FullName;
        var specializationTextBox = EntityEditorForm.CreateTextBox(100);
        specializationTextBox.Text = currentTrainer.Specialization;
        var phoneTextBox = EntityEditorForm.CreateTextBox(25);
        phoneTextBox.Text = currentTrainer.Phone;

        if (ShowEditor(
            "Изменение тренера",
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
            trainerRepository.UpdateTrainer(
                Trainer.CreateEntity(
                    currentTrainer.Id,
                    fullNameTextBox.Text.Trim(),
                    specializationTextBox.Text.Trim(),
                    phoneTextBox.Text.Trim()));
        }
    }

    public static void EditMembershipPlan(
        IMembershipPlanRepository membershipPlanRepository,
        MembershipPlan currentMembershipPlan)
    {
        var planNameTextBox = EntityEditorForm.CreateTextBox(100);
        planNameTextBox.Text = currentMembershipPlan.Name;
        var durationComboBox = EntityEditorForm.CreateEnumComboBox<MembershipDuration>();
        durationComboBox.SelectedItem = currentMembershipPlan.Duration;
        var priceNumericUpDown = EntityEditorForm.CreateNumericUpDown(0.01m, 1000000m, 2);
        priceNumericUpDown.Value = Math.Clamp(
            currentMembershipPlan.Price,
            priceNumericUpDown.Minimum,
            priceNumericUpDown.Maximum);

        if (ShowEditor(
            "Изменение вида абонемента",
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
            membershipPlanRepository.UpdateMembershipPlan(
                MembershipPlan.CreateEntity(
                    currentMembershipPlan.Id,
                    planNameTextBox.Text.Trim(),
                    (MembershipDuration)durationComboBox.SelectedItem!,
                    priceNumericUpDown.Value));
        }
    }

    public static void EditSubscription(
        ISubscriptionRepository subscriptionRepository,
        IClientRepository clientRepository,
        IMembershipPlanRepository membershipPlanRepository,
        Subscription currentSubscription)
    {
        var clients = clientRepository.ReadClients().ToList();
        var membershipPlans = membershipPlanRepository.ReadMembershipPlans().ToList();

        if (clients.Count == 0 || membershipPlans.Count == 0)
        {
            MessageBox.Show("Для редактирования нужны клиенты и виды абонементов.");
            return;
        }

        var clientComboBox = EntityEditorForm.CreateEntityComboBox(clients, nameof(Client.FullName));
        clientComboBox.SelectedItem = clients.FirstOrDefault(
            candidate => candidate.Id == currentSubscription.ClientId);
        var membershipPlanComboBox = EntityEditorForm.CreateEntityComboBox(membershipPlans, nameof(MembershipPlan.Name));
        membershipPlanComboBox.SelectedItem = membershipPlans.FirstOrDefault(
            candidate => candidate.Id == currentSubscription.MembershipPlanId);

        var startDatePicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Value = currentSubscription.StartDate
        };

        var endDatePicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Value = currentSubscription.EndDate
        };

        var paidAmountNumericUpDown = EntityEditorForm.CreateNumericUpDown(0, 1000000m, 2);
        paidAmountNumericUpDown.Value = Math.Clamp(
            currentSubscription.PaidAmount,
            paidAmountNumericUpDown.Minimum,
            paidAmountNumericUpDown.Maximum);

        if (ShowEditor(
            "Изменение абонемента",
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
            subscriptionRepository.UpdateSubscription(
                Subscription.CreateOperation(
                    currentSubscription.Id,
                    ((Client)clientComboBox.SelectedItem!).Id,
                    ((MembershipPlan)membershipPlanComboBox.SelectedItem!).Id,
                    startDatePicker.Value.Date,
                    endDatePicker.Value.Date,
                    paidAmountNumericUpDown.Value));
        }
    }

    public static void EditGroupSession(
        IGroupSessionRepository groupSessionRepository,
        ITrainerRepository trainerRepository,
        IAttendanceRepository attendanceRepository,
        GroupSession currentGroupSession)
    {
        var trainers = trainerRepository.ReadTrainers().ToList();

        if (trainers.Count == 0)
        {
            MessageBox.Show("Сначала добавьте тренера.");
            return;
        }

        var sessionTitleTextBox = EntityEditorForm.CreateTextBox(100);
        sessionTitleTextBox.Text = currentGroupSession.Title;
        var directionComboBox = EntityEditorForm.CreateEnumComboBox<FitnessDirection>();
        directionComboBox.SelectedItem = currentGroupSession.Direction;
        var trainerComboBox = EntityEditorForm.CreateEntityComboBox(trainers, nameof(Trainer.FullName));
        trainerComboBox.SelectedItem = trainers.FirstOrDefault(
            candidate => candidate.Id == currentGroupSession.TrainerId);

        var sessionStartPicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            ShowUpDown = true,
            Value = currentGroupSession.StartsAt
        };

        var capacityNumericUpDown = EntityEditorForm.CreateNumericUpDown(1, 500);
        capacityNumericUpDown.Value = currentGroupSession.Capacity;

        if (ShowEditor(
            "Изменение группового занятия",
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

                var registeredCount = attendanceRepository.ReadAttendances().Count(candidate =>
                    candidate.GroupSessionId == currentGroupSession.Id);
                if (capacityNumericUpDown.Value < registeredCount)
                {
                    return $"Нельзя установить вместимость меньше числа уже записанных клиентов ({registeredCount}).";
                }

                return null;
            }))
        {
            groupSessionRepository.UpdateGroupSession(
                GroupSession.CreateOperation(
                    currentGroupSession.Id,
                    sessionTitleTextBox.Text.Trim(),
                    (FitnessDirection)directionComboBox.SelectedItem!,
                    ((Trainer)trainerComboBox.SelectedItem!).Id,
                    sessionStartPicker.Value,
                    (int)capacityNumericUpDown.Value));
        }
    }

    public static void EditAttendance(
        IAttendanceRepository attendanceRepository,
        IClientRepository clientRepository,
        IGroupSessionRepository groupSessionRepository,
        Attendance currentAttendance)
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
        clientComboBox.SelectedItem = clients.FirstOrDefault(
            candidate => candidate.Id == currentAttendance.ClientId);
        var groupSessionComboBox = EntityEditorForm.CreateEntityComboBox(groupSessions, nameof(GroupSession.Title));
        groupSessionComboBox.SelectedItem = groupSessions.FirstOrDefault(
            candidate => candidate.Id == currentAttendance.GroupSessionId);

        var visitDatePicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            ShowUpDown = true,
            Value = currentAttendance.VisitDate
        };

        if (ShowEditor(
            "Изменение посещения",
            [
                ("Клиент:", nameof(clientComboBox), clientComboBox),
                ("Групповое занятие:", nameof(groupSessionComboBox), groupSessionComboBox),
                ("Дата посещения:", nameof(visitDatePicker), visitDatePicker)
            ],
            () =>
            {
                var selectedSession = (GroupSession)groupSessionComboBox.SelectedItem!;
                var selectedClient = (Client)clientComboBox.SelectedItem!;
                var registeredCount = attendanceRecords.Count(candidate =>
                    candidate.Id != currentAttendance.Id && candidate.GroupSessionId == selectedSession.Id);
                if (registeredCount >= selectedSession.Capacity)
                {
                    return "На выбранное занятие больше нет свободных мест.";
                }

                if (attendanceRecords.Any(candidate =>
                    candidate.Id != currentAttendance.Id &&
                    candidate.ClientId == selectedClient.Id &&
                    candidate.GroupSessionId == selectedSession.Id))
                {
                    return "Это посещение уже зарегистрировано.";
                }

                return null;
            }))
        {
            attendanceRepository.UpdateAttendance(
                Attendance.CreateLink(
                    currentAttendance.Id,
                    ((Client)clientComboBox.SelectedItem!).Id,
                    ((GroupSession)groupSessionComboBox.SelectedItem!).Id,
                    visitDatePicker.Value));
        }
    }
}
