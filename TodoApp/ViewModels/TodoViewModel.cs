using TodoApp.Models;

namespace TodoApp.ViewModels;

public class TodoViewModel
{
    public List<TodoItem> Todos { get; set; } = new List<TodoItem>();
    public string NewTodoText { get; set; } = string.Empty;
}
