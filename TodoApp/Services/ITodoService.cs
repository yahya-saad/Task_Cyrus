using TodoApp.Models;

namespace TodoApp.Services
{
    public interface ITodoService
    {
        List<TodoItem> GetAllTodos();
        void AddTodo(string text);
        void DeleteTodo(int id);
        void ToggleCompleted(int id);
    }
}