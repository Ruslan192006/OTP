namespace FitnessClub.Forms;

public class EntityListForm<T> : Form where T : class
{
    private readonly Func<IEnumerable<T>> _readEntities;
    private readonly Action _addEntity;
    private readonly Action<T> _editEntity;
    private readonly Action<T> _deleteEntity;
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

    public EntityListForm(
        string title,
        Func<IEnumerable<T>> readEntities,
        Action addEntity,
        Action<T> editEntity,
        Action<T> deleteEntity)
    {
        _readEntities = readEntities ?? throw new ArgumentNullException(nameof(readEntities));
        _addEntity = addEntity ?? throw new ArgumentNullException(nameof(addEntity));
        _editEntity = editEntity ?? throw new ArgumentNullException(nameof(editEntity));
        _deleteEntity = deleteEntity ?? throw new ArgumentNullException(nameof(deleteEntity));
        Name = nameof(EntityListForm<T>);
        Text = title;
        Width = 1000;
        Height = 560;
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

        var editButton = new Button
        {
            Name = "editButton",
            Text = "Изменить",
            Width = 120,
            Height = 30
        };

        var deleteButton = new Button
        {
            Name = "deleteButton",
            Text = "Удалить",
            Width = 120,
            Height = 30
        };

        var refreshButton = new Button
        {
            Name = "refreshButton",
            Text = "Обновить",
            Width = 120,
            Height = 30
        };

        addButton.Click += (_, _) => RunAction(_addEntity);
        editButton.Click += (_, _) =>
        {
            var selectedEntity = GetSelectedEntity();
            if (selectedEntity != null)
            {
                RunAction(() => _editEntity(selectedEntity));
            }
        };

        deleteButton.Click += (_, _) =>
        {
            var selectedEntity = GetSelectedEntity();
            if (selectedEntity == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                RunAction(() => _deleteEntity(selectedEntity));
            }
        };

        refreshButton.Click += (_, _) => RefreshRows();
        actionsPanel.Controls.AddRange([addButton, editButton, deleteButton, refreshButton]);
        Controls.Add(_entitiesGrid);
        Controls.Add(actionsPanel);
        Load += (_, _) => RefreshRows();
    }

    private T? GetSelectedEntity() => _entitiesGrid.CurrentRow?.DataBoundItem as T;

    private void RunAction(Action action)
    {
        try
        {
            action();
            RefreshRows();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка операции", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshRows()
    {
        _entitiesGrid.DataSource = null;
        _entitiesGrid.DataSource = _readEntities().ToList();
    }
}
