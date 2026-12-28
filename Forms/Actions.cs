using TodoListApp.Models;

namespace TodoListApp.Forms;

public partial class MainForm
{
    partial void Edit(TodoTask? item)
    {
        using var form = new TaskEditForm(item);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        Save(db =>
        {
            if (item == null) db.Tasks.Add(form.Item);
            else db.Tasks.Update(form.Item);
        });
    }

    partial void Delete(TodoTask item)
    {
        var answer = MessageBox.Show(this, $"Удалить «{item.Title}»?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer == DialogResult.Yes) Save(db => db.Tasks.Remove(item));
    }
}
