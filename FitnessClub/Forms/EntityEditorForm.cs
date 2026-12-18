namespace FitnessClub.Forms;

public class EntityEditorForm : Form
{
    private readonly Func<string?> _validate;

    public EntityEditorForm(
        string title,
        (string Label, string InputName, Control Input)[] fields,
        Func<string?> validate)
    {
        _validate = validate ?? throw new ArgumentNullException(nameof(validate));
        Name = nameof(EntityEditorForm);
        Text = title;
        Width = 540;
        Height = Math.Max(260, 145 + fields.Length * 43);
        MinimumSize = new Size(500, 300);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var editorLayout = new TableLayoutPanel
        {
            Name = "editorLayout",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = fields.Length + 1,
            Padding = new Padding(14),
            AutoScroll = true
        };

        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        var rowIndex = 0;
        foreach (var (labelText, inputName, input) in fields)
        {
            input.Name = inputName;
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(3, 5, 3, 5);
            editorLayout.Controls.Add(new Label
            {
                Name = inputName + "Label",
                Text = labelText,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 10, 3, 3)
            }, 0, rowIndex);
            editorLayout.Controls.Add(input, 1, rowIndex);
            rowIndex++;
        }

        var actionPanel = new FlowLayoutPanel
        {
            Name = "actionPanel",
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true
        };

        var saveButton = new Button
        {
            Name = "saveButton",
            Text = "Сохранить",
            Width = 125,
            Height = 32
        };

        var cancelButton = new Button
        {
            Name = "cancelButton",
            Text = "Отмена",
            Width = 125,
            Height = 32,
            DialogResult = DialogResult.Cancel
        };

        saveButton.Click += (_, _) =>
        {
            var validationError = _validate();
            if (validationError != null)
            {
                MessageBox.Show(validationError, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        actionPanel.Controls.Add(cancelButton);
        actionPanel.Controls.Add(saveButton);
        editorLayout.Controls.Add(actionPanel, 1, rowIndex);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
        Controls.Add(editorLayout);
    }

    public static TextBox CreateTextBox(int maxLength = 150) => new() { MaxLength = maxLength };

    public static NumericUpDown CreateNumericUpDown(decimal minimum, decimal maximum, int decimalPlaces = 0) =>
        new()
        {
            Minimum = minimum,
            Maximum = maximum,
            DecimalPlaces = decimalPlaces,
            Dock = DockStyle.Fill,
            ThousandsSeparator = true
        };

    public static ComboBox CreateEnumComboBox<T>() where T : struct, Enum
    {
        var selectionComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = Enum.GetValues<T>(),
            FormattingEnabled = true
        };

        selectionComboBox.Format += (_, e) => e.Value = e.ListItem?.ToString() switch
        {
            "SingleVisit" => "Разовое посещение",
            "Monthly" => "Месячный",
            "Annual" => "Годовой",
            "Yoga" => "Йога",
            "Pilates" => "Пилатес",
            "Gym" => "Тренажёрный зал",
            _ => e.Value?.ToString()
        };

        return selectionComboBox;
    }

    public static ComboBox CreateEntityComboBox<T>(IEnumerable<T> items, string displayMember) where T : class
    {
        var selectionComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = displayMember
        };

        selectionComboBox.DataSource = items.ToList();
        return selectionComboBox;
    }
}
