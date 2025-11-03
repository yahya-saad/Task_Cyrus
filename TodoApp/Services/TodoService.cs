using TodoApp.Models;

namespace TodoApp.Services
{
    public class TodoService : ITodoService
    {
        private readonly List<TodoItem> _todos = new List<TodoItem>();
        private int _nextId = 0;

        public List<TodoItem> GetAllTodos() => _todos.OrderBy(t => t.IsCompleted).ThenByDescending(t => t.CreatedAt).ToList();


        public void AddTodo(string text) => _todos.Add(new TodoItem
        {
            Id = ++_nextId,
            Text = text.Trim(),
        });


        public void DeleteTodo(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
                _todos.Remove(todo);
        }

        public void ToggleCompleted(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
                todo.IsCompleted = !todo.IsCompleted;
        }
    }
}