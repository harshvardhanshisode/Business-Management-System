
using BMS.BLL.Interfaces;
using BMS.DAL.Interfaces;
using BMS.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;

namespace BMS.UI.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;

        public OrderController(
            IOrderService orderService,
            ICustomerRepository customerRepository,
            IProductRepository productRepository)
        {
            _orderService = orderService;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
        }

       
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Admin");
            }

            var orders = _orderService.GetAllOrders();
            return View(orders);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Admin");
            }

            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Order order)
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Admin");
            }

            try
            {
                _orderService.AddOrder(order);
                TempData["Success"] = "Order placed successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                LoadDropdowns();
                return View(order);
            }
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Admin");
            }

            try
            {
                _orderService.UpdateOrderStatus(id, status);
                TempData["Success"] =
                    "Order status updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

       
        private void LoadDropdowns()
        {
            ViewBag.Customers = new SelectList(
                _customerRepository.GetAll(), "Id", "Name");

            ViewBag.Products = new SelectList(
                _productRepository.GetAll(), "Id", "Name");
        }
    }
}
