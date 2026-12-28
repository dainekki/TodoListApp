using TodoListApp.Models;

namespace TodoListApp.Forms;

public class TaskEditForm : Form
{
    public TodoTask Item { get; }
    readonly TextBox nameBox = new() { MaxLength = 150 };
    readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short };
    readonly CheckBox status = new() { Text = "Задача выполнена" };
    readonly TextBox description = new() { Multiline = true, MaxLength = 500, ScrollBars = ScrollBars.Vertical };

    public TaskEditForm(TodoTask? existing = null)
    {
        Item = existing ?? new TodoTask();
        Text = existing == null ? "Добавление" : "Редактирование";
        Font = new Font("Segoe UI", 10);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(440, 390);
        nameBox.Text = Item.Title;
        status.Checked = Item.IsCompleted;
        description.Text = Item.Description;
        date.ShowCheckBox = true;
        date.Value = Item.DueDate ?? DateTime.Today;
        date.Checked = Item.DueDate.HasValue;
        Field("Название задачи", nameBox, 16);
        Field("Описание", description, 80, 84);
        Field("Срок (снимите галочку, если срока нет)", date, 202);
        status.SetBounds(20, 270, 395, 32);
        var ok = new Button { Text = "Сохранить", BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };
        ok.SetBounds(163, 327, 130, 40);
        cancel.SetBounds(301, 327, 119, 40);
        Controls.AddRange([status, ok, cancel]);
        AcceptButton = ok;
        CancelButton = cancel;
        ok.Click += (_, _) => SaveItem();
    }

    void Field(string text, Control control, int y, int height = 30)
    {
        var label = new Label { Text = text };
        label.SetBounds(20, y, 400, 23);
        control.SetBounds(20, y + 25, 400, height);
        Controls.AddRange([label, control]);
    }

    void SaveItem()
    {
        if (string.IsNullOrWhiteSpace(nameBox.Text))
        {
            MessageBox.Show(this, "Введите название.");
            nameBox.Focus();
            return;
        }
        Item.Description = string.IsNullOrWhiteSpace(description.Text) ? null : description.Text.Trim();
        Item.DueDate = date.Checked ? date.Value.Date : null;
        Item.Title = nameBox.Text.Trim();
        Item.IsCompleted = status.Checked;
        DialogResult = DialogResult.OK;
    }
}
