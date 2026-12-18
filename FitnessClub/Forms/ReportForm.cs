using FitnessClub.Reports;
using FitnessClub.Repositories;
using Serilog;

namespace FitnessClub.Forms;

internal sealed class ReportForm : Form
{
    private readonly TableLayoutPanel _reportLayout = new()
    {
        Name = "reportLayout",
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        ColumnCount = 1,
        Dock = DockStyle.Fill,
        Padding = new Padding(16),
    };

    private ReportForm(string title)
    {
        Name = nameof(ReportForm);
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ShowInTaskbar = false;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        MinimumSize = new Size(420, 0);
        Controls.Add(_reportLayout);
    }

    public static ReportForm ForCatalogs(CatalogReport report)
    {
        var form = new ReportForm("Справочники в Word");
        form.AddLabel("catalogSelectionLabel", "Выберите справочники для выгрузки:");
        (Catalogs Catalog, CheckBox Control)[] catalogChoices =
        [
            (Catalogs.Clients, form.AddCheckBox("clientsCheckBox", "Клиенты")),
            (Catalogs.Trainers, form.AddCheckBox("trainersCheckBox", "Тренеры")),
            (Catalogs.MembershipPlans, form.AddCheckBox("membershipPlansCheckBox", "Виды абонементов"))
        ];
        form.AddButtons(() =>
        {
            var selected = catalogChoices.Where(choice => choice.Control.Checked).ToList();
            if (selected.Count == 0)
            {
                form.ShowValidation("Выберите хотя бы один справочник.", catalogChoices[0].Control);
                return;
            }

            var catalogs = selected.Aggregate(Catalogs.None, (value, choice) => value | choice.Catalog);
            var parameters = string.Join(", ", selected.Select(choice => choice.Control.Text));
            form.Save("Word (*.docx)|*.docx", "docx", "Справочники", parameters,
                output => report.Write(output, catalogs));
        });
        return form;
    }

    public static ReportForm ForOperations(ClientOperationsReport report, IMembershipPlanRepository plans,
        IGroupSessionRepository sessions)
    {
        var form = new ReportForm("Операции по клиентам в Excel");
        form.AddLabel("periodHintLabel", "Период включает обе выбранные даты.");
        var today = DateTime.Today;
        var startDatePicker = form.AddDate("startDatePicker", "С", new DateTime(today.Year, today.Month, 1));
        var endDatePicker = form.AddDate("endDatePicker", "По", today);
        var membershipPlanComboBox = form.AddReportFilter("membershipPlanComboBox", "Вид абонемента", "Все виды абонементов");
        var groupSessionComboBox = form.AddReportFilter("groupSessionComboBox", "Групповое занятие", "Все занятия");
        form.AddLabel("sessionFilterHintLabel", "Выбор конкретного занятия оставляет в отчёте только посещения.");
        form.Shown += (_, _) =>
        {
            try
            {
                var options = plans.ReadMembershipPlans().OrderBy(plan => plan.Name).ThenBy(plan => plan.Id)
                    .Select(plan => new FilterOption(plan.Id, $"{plan.Name} (№{plan.Id})"));
                membershipPlanComboBox.Items.AddRange(options.ToArray());
                var sessionOptions = sessions.ReadGroupSessions()
                    .OrderBy(session => session.Title).ThenBy(session => session.StartsAt).ThenBy(session => session.Id)
                    .Select(session => new FilterOption(session.Id,
                        $"{session.Title} — {session.StartsAt:dd.MM.yyyy HH:mm} (№{session.Id})"));
                groupSessionComboBox.Items.AddRange(sessionOptions.ToArray());
            }
            catch (Exception exception)
            {
                Log.Error(exception, "Ошибка загрузки параметров для отчёта Excel");
                MessageBox.Show(form, $"Не удалось загрузить параметры отчёта.\n{exception.Message}",
                    form.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        };

        form.AddButtons(() =>
        {
            var start = startDatePicker.Value.Date;
            var end = endDatePicker.Value.Date;
            if (start > end)
            {
                form.ShowValidation("Дата окончания должна быть не раньше даты начала.", endDatePicker);
                return;
            }

            var selectedPlan = (FilterOption)membershipPlanComboBox.SelectedItem!;
            var selectedSession = (FilterOption)groupSessionComboBox.SelectedItem!;
            var planSuffix = selectedPlan.Id is int planId ? $"_абонемент-{planId}" : "";
            var sessionSuffix = selectedSession.Id is int sessionId ? $"_занятие-{sessionId}" : "";
            form.Save("Excel (*.xlsx)|*.xlsx", "xlsx",
                $"Операции_{start:yyyy-MM-dd}_{end:yyyy-MM-dd}{planSuffix}{sessionSuffix}",
                $"{start:dd.MM.yyyy} — {end:dd.MM.yyyy}, {selectedPlan.Label}, {selectedSession.Label}",
                output => report.Write(output, start, end, selectedPlan.Id, selectedSession.Id));
        });
        return form;
    }

    private ComboBox AddReportFilter(string controlName, string label, string allLabel)
    {
        AddLabel(controlName + "Label", label);

        var filterComboBox = new ComboBox
        {
            Name = controlName,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(FilterOption.Label),
            Width = 340,
            DropDownWidth = 480
        };

        filterComboBox.Items.Add(new FilterOption(null, allLabel));
        filterComboBox.SelectedIndex = 0;
        _reportLayout.Controls.Add(filterComboBox);
        return filterComboBox;
    }

    private sealed record FilterOption(int? Id, string Label);

    public static ReportForm ForAttendance(AttendanceReport report)
    {
        var form = new ReportForm("Диаграмма посещений в PDF");
        var visitDatePicker = form.AddDate("visitDatePicker", "Дата посещения", DateTime.Today);
        form.AddButtons(() =>
        {
            var date = visitDatePicker.Value.Date;
            form.Save("PDF (*.pdf)|*.pdf", "pdf", $"Посещения_{date:yyyy-MM-dd}",
                date.ToString("dd.MM.yyyy"), output => report.Write(output, date));
        });
        return form;
    }

    private void AddLabel(string controlName, string text) => _reportLayout.Controls.Add(new Label
    {
        Name = controlName,
        Text = text,
        AutoSize = true,
        Margin = new Padding(3, 5, 3, 4)
    });

    private CheckBox AddCheckBox(string controlName, string text)
    {
        var catalogCheckBox = new CheckBox
        {
            Name = controlName,
            Text = text,
            AutoSize = true,
            Checked = true
        };

        _reportLayout.Controls.Add(catalogCheckBox);
        return catalogCheckBox;
    }

    private DateTimePicker AddDate(string controlName, string label, DateTime initialValue)
    {
        AddLabel(controlName + "Label", label);

        var datePicker = new DateTimePicker
        {
            Name = controlName,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy",
            Width = 140,
            Value = initialValue
        };

        _reportLayout.Controls.Add(datePicker);
        return datePicker;
    }

    private void AddButtons(Action generateReport)
    {
        var reportActionsPanel = new FlowLayoutPanel
        {
            Name = "reportActionsPanel",
            AutoSize = true,
            Margin = new Padding(0, 12, 0, 0)
        };

        var generateReportButton = new Button
        {
            Name = "generateReportButton",
            Text = "Сформировать…",
            AutoSize = true
        };

        var closeButton = new Button
        {
            Name = "closeButton",
            Text = "Закрыть",
            AutoSize = true,
            DialogResult = DialogResult.Cancel
        };

        generateReportButton.Click += (_, _) => generateReport();
        reportActionsPanel.Controls.AddRange([generateReportButton, closeButton]);
        _reportLayout.Controls.Add(reportActionsPanel);
        AcceptButton = generateReportButton;
        CancelButton = closeButton;
    }

    private void ShowValidation(string message, Control control)
    {
        Log.Warning("Некорректные параметры отчёта {Report}: {Reason}", Text, message);
        MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        control.Focus();
    }

    private void Save(string filter, string extension, string name, string parameters, Action<Stream> write)
    {
        using var saveReportDialog = new SaveFileDialog
        {
            Title = "Сохранить отчёт",
            Filter = filter,
            DefaultExt = extension,
            AddExtension = true,
            OverwritePrompt = true,
            RestoreDirectory = true,
            FileName = name
        };

        if (saveReportDialog.ShowDialog(this) != DialogResult.OK)
            return;

        string destination = saveReportDialog.FileName;
        if (!Path.GetExtension(destination).Equals("." + extension, StringComparison.OrdinalIgnoreCase))
        {
            ShowValidation($"Укажите имя файла с расширением .{extension}.", AcceptButton as Control ?? this);
            return;
        }

        Log.Information("Формирование отчёта {Report}. Параметры: {Parameters}. Файл: {Path}",
            Text, parameters, destination);
        string? temporary = null;
        try
        {
            UseWaitCursor = true;
            var candidate = Path.Combine(Path.GetDirectoryName(destination)!, $"{Guid.NewGuid():N}.fitnessclub-report.tmp");
            using (var stream = new FileStream(candidate, FileMode.CreateNew, FileAccess.ReadWrite))
            {
                temporary = candidate;
                write(stream);
            }
            File.Move(temporary, destination, overwrite: true);
            temporary = null;
            Log.Information("Отчёт {Report} сформирован. Параметры: {Parameters}. Файл: {Path}",
                Text, parameters, destination);
            MessageBox.Show(this, $"Отчёт сохранён:\n{destination}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            Log.Error(exception, "Ошибка формирования отчёта {Report}. Параметры: {Parameters}. Файл: {Path}",
                Text, parameters, destination);
            MessageBox.Show(this, $"Не удалось сохранить отчёт.\n{exception.Message}", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
            if (temporary is not null)
            {
                try
                {
                    File.Delete(temporary);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Log.Warning(exception, "Не удалось удалить временный файл отчёта {Path}", temporary);
                }
            }
        }
    }
}
