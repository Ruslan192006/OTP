namespace FitnessClub.Forms;

public class EntityListForm<T> : Form where T : class
{
    private readonly Func<IEnumerable<T>> _readEntities;
    private readonly Action _addEntity;
    private readonly DataGridView _entitiesGrid = new()
    {
        Name = "entitiesGrid",
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public EntityListForm(string title, Func<IEnumerable<T>> readEntities, Action addEntity)
    {
        _readEntities = readEntities ?? throw new ArgumentNullException(nameof(readEntities));
        _addEntity = addEntity ?? throw new ArgumentNullException(nameof(addEntity));
        Name = nameof(EntityListForm<T>);
        Text = title;
        Width = 900;
        Height = 520;
        StartPosition = FormStartPosition.CenterParent;

        var actionsPanel = new FlowLayoutPanel
        {
            Name = "actionsPanel",
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(8)
        };

        var addButton = new Button
        {
            Name = "addButton",
            Text = "Добавить",
            Width = 120,
            Height = 30
        };

        addButton.Click += (_, _) =>
        {
            _addEntity();
            RefreshRows();
        };

        var refreshButton = new Button
        {
            Name = "refreshButton",
            Text = "Обновить",
            Width = 120,
            Height = 30
        };

        refreshButton.Click += (_, _) => RefreshRows();
        actionsPanel.Controls.Add(addButton);
        actionsPanel.Controls.Add(refreshButton);
        Controls.Add(_entitiesGrid);
        Controls.Add(actionsPanel);
        Load += (_, _) => RefreshRows();
    }

    private void RefreshRows()
    {
        _entitiesGrid.DataSource = null;
        _entitiesGrid.DataSource = _readEntities().ToList();
    }
}
