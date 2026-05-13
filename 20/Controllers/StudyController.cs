using Microsoft.AspNetCore.Mvc;
using pr19.Models;
using pr19.Services;

namespace pr19.Controllers
{
    public class StudyController : Controller
    {
        private readonly IStudyTaskService _service;

        public StudyController(IStudyTaskService service)
        {
            _service = service;
        }

        // /Study/Upcoming
        public IActionResult Upcoming()
        {
            var tasks = _service.GetTasks();

            ViewBag.Title = "Планировщик учёбы";

            return View(tasks);
        }

        [HttpPost]
        public IActionResult Add(StudyTaskViewModel task)
        {
            if (ModelState.IsValid)
            {
                _service.AddTask(task);

                TempData["Message"] =
                    "Задача успешно добавлена";

                return RedirectToAction("Upcoming");
            }

            return View("Upcoming",
                _service.GetTasks());
        }
    }
}