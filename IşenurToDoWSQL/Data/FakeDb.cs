using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using SQLite;

namespace CetTodoApp.Data;

public static class FakeDb
{
    static SQLiteAsyncConnection database;

    static async Task Init()
    {
        if (database != null)
            return;

        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "todos_friend.db3");
        database = new SQLiteAsyncConnection(dbPath);
        await database.CreateTableAsync<TodoItem>();
    }

    public static async Task InitAsync()
    {
        await Init();
    }

    public static async Task<List<TodoItem>> GetAllAsync()
    {
        await Init();
        return await database.Table<TodoItem>().ToListAsync();
    }

    public static async Task AddToDoAsync(TodoItem item)
    {
        await Init();
        await database.InsertAsync(item);
    }

    public static async Task AddToDoAsync(string title, DateTime dueDate)
    {
        await Init();
        var item = new TodoItem
        {
            Title = title,
            DueDate = dueDate,
            IsComplete = false
        };
        await database.InsertAsync(item);
    }

    public static async Task ChangeCompletionStatusAsync(TodoItem item)
    {
        await Init();
        item.IsComplete = !item.IsComplete;
        await database.UpdateAsync(item);
    }
}
