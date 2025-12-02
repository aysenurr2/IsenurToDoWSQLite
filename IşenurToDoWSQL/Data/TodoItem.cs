using System;
using SQLite;

namespace CetTodoApp.Data;

public class TodoItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsComplete { get; set; }

    public bool IsOverdue
    {
        get { return !IsComplete && DueDate.Date < DateTime.Now.Date; }
    }
}
