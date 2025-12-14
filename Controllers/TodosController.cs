using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using tp_TODO.Filters;
using tp_TODO.Services;
using tp_TODO.ViewModels;

namespace tp_TODO.Controllers
{
    [ServiceFilter(typeof(AuthFilter))]
    [ServiceFilter(typeof(ThemeFilter))]
    [ServiceFilter(typeof(LogFilter))]
    public class TodosController : Controller
    {
        private readonly TodoService service;

        public TodosController(TodoService todoService)
        {
            service = todoService;
        }

        public IActionResult Edit(string title)
        {
            TodoEditVm vm = service.GetEditVmByTitle(title);
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(TodoEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            service.EditTodo(vm);
            return RedirectToAction(nameof(List));
        }

        private object List()
        {
            throw new NotImplementedException();
        }
    }

    internal class LogFilter
    {
    }

    internal class ThemeFilter
    {
    }
}
