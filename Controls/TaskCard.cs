using TodoListApp.Models;

namespace TodoListApp.Controls;

public class TaskCard : UserControl
{
    public event EventHandler<TodoTask>? OnEditRequested;
    public event EventHandler<TodoTask>? OnDeleteRequested;
    public event EventHandler<TodoTask>? OnStatusChanged;
    public TodoTask TaskData { get; private set; } = null!;
    readonly Label title = new() { AutoEllipsis = true, UseMnemonic = false };
    readonly Label details = new() { AutoEllipsis = true, UseMnemonic = false };
    readonly Label date = new();
    readonly CheckBox status = new() { Text = "Выполнено" };
    readonly Button edit = new() { Text = "Изменить" };
    readonly Button remove = new() { Text = "Удалить", ForeColor = Color.Firebrick };

    public TaskCard()
    {
        Size = new Size(640, 115);
        Margin = new Padding(0, 0, 0, 10);
        Controls.AddRange([title, details, date, status, edit, remove]);
        title.SetBounds(14, 9, 388, 26);
        details.SetBounds(14, 38, 388, 44);
        date.SetBounds(14, 84, 388, 26);
        status.SetBounds(422, 14, 200, 30);
        edit.SetBounds(420, 58, 102, 36);
        remove.SetBounds(528, 58, 100, 36);
        foreach (var item in new[] { title, details, date })
            item.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        foreach (var item in new Control[] { edit, remove, status })
            item.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        edit.Click += (_, _) => OnEditRequested?.Invoke(this, TaskData);
        remove.Click += (_, _) => OnDeleteRequested?.Invoke(this, TaskData);
        status.Click += (_, _) =>
        {
            TaskData.IsCompleted = status.Checked;
            RefreshStyle();
            OnStatusChanged?.Invoke(this, TaskData);
        };
    }

    public void BindData(TodoTask item)
    {
        TaskData = item;
        title.Text = item.Title;
        status.Checked = item.IsCompleted;
        details.Text = string.IsNullOrWhiteSpace(item.Description) ? "Без описания" : item.Description;
        date.Text = item.DueDate.HasValue ? $"Срок · {item.DueDate:dd.MM.yyyy}" : "Без срока";
        RefreshStyle();
    }

    void RefreshStyle()
    {
        bool muted = TaskData.IsCompleted;
        title.Font = new Font(Font, muted ? FontStyle.Bold | FontStyle.Strikeout : FontStyle.Bold);
        title.ForeColor = muted ? Color.Gray : Color.FromArgb(25, 45, 70);
        BackColor = muted ? Color.WhiteSmoke : Color.White;
        date.ForeColor = !muted && TaskData.DueDate < DateTime.Today ? Color.Firebrick : Color.Teal;
    }
}
