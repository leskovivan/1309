using System.Diagnostics;
using _1309.Filters;
using _1309.Models;
using Microsoft.AspNetCore.Mvc;
using Task = _1309.Models.Task;

namespace _1309.Controllers
{
    public class HomeController : Controller
    {
        private readonly TaskRepository taskRepository;

        public HomeController(TaskRepository taskRepository)
        {
            this.taskRepository = taskRepository;
        }

        public IActionResult Index()
        {
            return View(taskRepository.GetAllTasks());
        }

        [TimestampFilter]
        [HttpPost]
        public IActionResult UpdateTask(Task task)
        {
            if (task != null)
            {
                taskRepository.UpdateTask(task);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}