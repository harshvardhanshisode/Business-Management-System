using BMS.BLL.Interfaces;
using BMS.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace BMS.UI.Controllers
{
    public class EmployeeTaskController : Controller
    {
        private readonly IEmployeeTaskService _taskService;
        private readonly IEmployeeService _employeeService;

        public EmployeeTaskController(
            IEmployeeTaskService taskService,
            IEmployeeService employeeService)
        {
            _taskService = taskService;
            _employeeService = employeeService;
        }

        [HttpGet]
        public IActionResult Assign()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
                return RedirectToAction("Login", "Admin");

            ViewBag.Employees = _employeeService.GetAllEmployees();
            return View();
        }

        [HttpPost]
        public IActionResult Assign(EmployeeTask employeeTask)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
                return RedirectToAction("Login", "Admin");

            try
            {
                _taskService.AssignTask(employeeTask);
                TempData["Success"] = "Task assigned successfully.";
                return RedirectToAction("AllTasks");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Employees = _employeeService.GetAllEmployees();
                return View(employeeTask);
            }
        }

        public IActionResult AllTasks()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
                return RedirectToAction("Login", "Admin");

            return View(_taskService.GetAllTasks());
        }
    }
}