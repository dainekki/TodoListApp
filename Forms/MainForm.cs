using Microsoft.EntityFrameworkCore;
using TodoListApp.Controls;
using TodoListApp.Data;
using TodoListApp.Models;

namespace TodoListApp.Forms;

public partial class MainForm : Form
{
    readonly FlowLayoutPanel list = new()
    {
        Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
        WrapContents = false, AutoScroll = true
    };
    readonly Label summary = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    readonly Button add = new() { Text = "+ Добавить", Dock = DockStyle.Right, Width = 145,
        BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

    public MainForm()
    {
        Text = "Список задач";
        Font = new Font("Segoe UI", 10);
        MinimumSize = new Size(680, 380);
        ClientSize = new Size(790, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Padding = new Padding(18);
        BackColor = Color.FromArgb(237, 241, 245);
        var header = new Panel { Dock = DockStyle.Top, Height = 62, Padding = new Padding(0, 4, 0, 14) };
        header.Controls.Add(summary);
        header.Controls.Add(add);
        Controls.Add(list);
        Controls.Add(header);
        list.ClientSizeChanged += (_, _) => ResizeCards();
        add.Click += (_, _) => Edit(null);
        Shown += (_, _) => LoadItems();
    }

    void ResizeCards()
    {
        foreach (Control card in list.Controls)
            card.Width = Math.Max(1, list.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
    }

    void LoadItems()
    {
        list.SuspendLayout();
        try
        {
            using var db = new AppDbContext();
            db.Database.Migrate();
            var items = db.Tasks.AsNoTracking()
                .OrderBy(x => x.IsCompleted).ThenByDescending(x => x.CreatedAt).ToList();
            summary.Text = $"Мои задачи    •    Выполнено {items.Count(x => x.IsCompleted)} из {items.Count}";
            while (list.Controls.Count > 0) list.Controls[0].Dispose();
            if (items.Count == 0)
                list.Controls.Add(new Label { Text = "Список пуст. Нажмите «Добавить».", Height = 42 });
            foreach (var item in items)
            {
                var card = new TaskCard();
                card.BindData(item);
                card.OnStatusChanged += (_, row) => Save(db => db.Tasks.Update(row));
                card.OnEditRequested += (_, row) => Edit(row);
                card.OnDeleteRequested += (_, row) => Delete(row);
                list.Controls.Add(card);
            }
            ResizeCards();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.GetBaseException().Message, "Ошибка загрузки");
        }
        finally { list.ResumeLayout(); }
    }

    void Save(Action<AppDbContext> change)
    {
        try
        {
            using var db = new AppDbContext();
            change(db);
            db.SaveChanges();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.GetBaseException().Message, "Не удалось сохранить");
        }
        LoadItems();
    }

    partial void Edit(TodoTask? item);
    partial void Delete(TodoTask item);
}
