using Microsoft.EntityFrameworkCore;
using TodoListApp.Models;

namespace TodoListApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<TodoTask> Tasks => Set<TodoTask>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TodoListApp");
        Directory.CreateDirectory(folder);
        options.UseSqlite(new System.Data.Common.DbConnectionStringBuilder { ["Data Source"] = Path.Combine(folder, "todolist.db") }.ToString());
    }
}
