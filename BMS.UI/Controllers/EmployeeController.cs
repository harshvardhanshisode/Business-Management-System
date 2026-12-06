
using Microsoft.Extensions.DependencyInjection;
using BMS.BLL.Interfaces;
using BMS.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace BMS.UI.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeAccountService _employeeAccountService;

        public EmployeeController(
            IEmployeeService employeeService,
            IEmployeeAccountService employeeAccountService)
        {
            _employeeService = employeeService;
            _employeeAccountService = employeeAccountService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            bool isValid = _employeeAccountService.Login(email, password);

            if (!isValid)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            HttpContext.Session.SetString("EmployeeEmail", email.Trim());

            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("EmployeeEmail")))
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("EmployeeEmail");
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpGet]
        public IActionResult MyTasks()
        {
            var email = HttpContext.Session.GetString("EmployeeEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            var employee = _employeeAccountService.GetProfile(email);

            if (employee == null)
                return RedirectToAction("Login");

            var tasks = HttpContext.RequestServices
                .GetRequiredService<IEmployeeTaskService>()
                .GetEmployeeTasks(employee.Id);

            return View(tasks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateTaskStatus(int taskId, string status)
        {
            var email = HttpContext.Session.GetString("EmployeeEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            var employee = _employeeAccountService.GetProfile(email);

            if (employee == null)
                return RedirectToAction("Login");

            var taskService = HttpContext.RequestServices
                .GetRequiredService<IEmployeeTaskService>();

            bool updated = taskService.UpdateTaskStatus(
                taskId, employee.Id, status);

            TempData[updated ? "Success" : "Error"] =
                updated ? "Task status updated." : "Unable to update task status.";

            return RedirectToAction("MyTasks");
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            try
            {
                _employeeService.AddEmployee(employee);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(employee);
            }
        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            try
            {
                _employeeService.UpdateEmployee(employee);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(employee);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _employeeService.DeleteEmployee(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var email = HttpContext.Session.GetString("EmployeeEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            var employee = _employeeAccountService.GetProfile(email);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpGet]
        public IActionResult EditProfile()
        {
            var email = HttpContext.Session.GetString("EmployeeEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            var employee = _employeeAccountService.GetProfile(email);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(
            string name,
            string email,
            string department)
        {
            var currentEmail = HttpContext.Session.GetString("EmployeeEmail");

            if (string.IsNullOrEmpty(currentEmail))
                return RedirectToAction("Login");

            bool updated = _employeeAccountService.UpdateProfile(
                currentEmail, name, email, department);

            if (!updated)
            {
                ViewBag.Error = "Unable to update profile. Check your details or email.";
                var employee = _employeeAccountService.GetProfile(currentEmail);

                if (employee == null)
                    return NotFound();

                return View(employee);
            }

            HttpContext.Session.SetString("EmployeeEmail", email.Trim().ToLowerInvariant());

            TempData["Success"] = "Profile updated successfully!";

            return RedirectToAction("Profile");
        }

        [HttpGet]
        public IActionResult MyAttendance()
        {
            var email = HttpContext.Session.GetString("EmployeeEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            var employee = _employeeAccountService.GetProfile(email);

            if (employee == null)
                return RedirectToAction("Login");

            var attendanceService = HttpContext.RequestServices
                .GetRequiredService<IAttendanceService>();

            var attendance = attendanceService.GetEmployeeAttendance(employee.Id);

            return View(attendance);
        }
    }
}
