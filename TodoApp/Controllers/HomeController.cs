using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    public class HomeController(ITodoService todoService) : Controller
    {

        public IActionResult Index()
        {
            var todos = todoService.GetAllTodos();
            return View(todos);
        }

        [HttpPost]
        public IActionResult AddTodo(string todoText)
        {
            if (!string.IsNullOrWhiteSpace(todoText))
            {
                todoService.AddTodo(todoText);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteTodo(int id)
        {
            todoService.DeleteTodo(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult ToggleCompleted(int id)
        {
            todoService.ToggleCompleted(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
