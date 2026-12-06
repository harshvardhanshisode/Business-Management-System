
using BMS.BLL.Services;
using BMS.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace BMS.UI.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeAccountService _employeeAccountService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;

        public AdminController(
            IAdminService adminService,
            IEmployeeService employeeService,
            IEmployeeAccountService employeeAccountService,
            ICustomerService customerService,
            IProductService productService,
            IOrderService orderService)
        {
            _adminService = adminService;
            _employeeService = employeeService;
            _employeeAccountService = employeeAccountService;
            _customerService = customerService;
            _productService = productService;
            _orderService = orderService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string name, string email, string password)
        {
            bool result = _adminService.RegisterAdmin(name, email, password);

            if (result)
                return RedirectToAction("Login");

            ViewBag.Error = "Registration failed. Check details or email.";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            bool result = _adminService.Login(email, password);

            if (result)
            {
                HttpContext.Session.SetString("AdminEmail", email);
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        public IActionResult Dashboard()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login");
            }

            var employees = _employeeService.GetAllEmployees();
            var customers = _customerService.GetAllCustomers();
            var products = _productService.GetAllProducts();
            var orders = _orderService.GetAllOrders();

            ViewBag.EmployeeCount = employees.Count;
            ViewBag.CustomerCount = customers.Count;
            ViewBag.ProductCount = products.Count;
            ViewBag.OrderCount = orders.Count;

            ViewBag.RecentOrders = orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToList();

            ViewBag.AdminEmail =
                HttpContext.Session.GetString("AdminEmail");

            return View();
        }

        [HttpGet]
        public IActionResult CreateEmployeeAccount()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login");
            }

            ViewBag.Employees = _employeeService.GetAllEmployees();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEmployeeAccount(
            int employeeId, string email, string password)
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login");
            }

            bool result = _employeeAccountService.CreateEmployeeAccount(
                employeeId, email, password);

            if (result)
                ViewBag.Success = "Employee account created successfully.";
            else
                ViewBag.Error = "Account creation failed. Check employee, email or password.";

            ViewBag.Employees = _employeeService.GetAllEmployees();
            return View();
        }

       
        [HttpGet]
        public IActionResult ResetEmployeePassword()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login");
            }

            ViewBag.Employees = _employeeService.GetAllEmployees();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetEmployeePassword(
            int employeeId, string newPassword)
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login");
            }

            bool result = _employeeAccountService.ResetPassword(
                employeeId, newPassword);

            ViewBag.Employees = _employeeService.GetAllEmployees();

            if (result)
                ViewBag.Success = "Employee password updated successfully.";
            else
                ViewBag.Error = "Password update failed. Check employee and password.";

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
