
using BMS.BLL.Interfaces;
using BMS.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace BMS.UI.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly ICustomerAccountService _accountService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;

        public CustomerController(
            ICustomerService customerService,
            ICustomerAccountService accountService,
            IProductService productService,
            IOrderService orderService)
        {
            _customerService = customerService;
            _accountService = accountService;
            _productService = productService;
            _orderService = orderService;
        }

       
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(
            string name, string email, string phone,
            string address, string password)
        {
            bool result = _accountService.RegisterCustomer(
                name, email, phone, address, password);

            if (!result)
            {
                ViewBag.Error = "Registration failed. Check your details or email.";
                return View();
            }

            return RedirectToAction(nameof(Login));
        }

    
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            bool result = _accountService.Login(email, password);

            if (!result)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            HttpContext.Session.SetString("CustomerEmail", email);

            return RedirectToAction(nameof(Dashboard));
        }

        public IActionResult Dashboard()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("CustomerEmail")))
            {
                return RedirectToAction(nameof(Login));
            }

            var products = _productService.GetAllProducts();

            return View(products);
        }
        
        public IActionResult MyOrders()
        {
            var email = HttpContext.Session.GetString("CustomerEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction(nameof(Login));

            var customerId = _accountService.GetCustomerIdByEmail(email);

            if (customerId == null)
                return RedirectToAction(nameof(Login));

            var orders = _orderService.GetOrdersByCustomerId(customerId.Value);

            return View(orders);
        }

    
        public IActionResult PlaceOrder()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("CustomerEmail")))
            {
                return RedirectToAction(nameof(Login));
            }

            var products = _productService.GetAllProducts()
                .Where(p => p.Quantity > 0)
                .ToList();

            return View(products);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder(int productId, int quantity)
        {
            var email = HttpContext.Session.GetString("CustomerEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction(nameof(Login));

            try
            {
                int? customerId =
                    _accountService.GetCustomerIdByEmail(email);

                if (customerId == null)
                {
                    return RedirectToAction(nameof(Login));
                }

                var order = new Order
                {
                    CustomerId = customerId.Value,
                    ProductId = productId,
                    Quantity = quantity
                };

                _orderService.AddOrder(order);

                TempData["Success"] =
                    "Your order has been placed successfully!";

                return RedirectToAction(nameof(Dashboard));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(PlaceOrder));
            }
        }

       
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("CustomerEmail");
            return RedirectToAction(nameof(Login));
        }


        public IActionResult Index()
        {
            var customers = _customerService.GetAllCustomers();
            return View(customers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            try
            {
                _customerService.AddCustomer(customer);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(customer);
            }
        }

        public IActionResult Edit(int id)
        {
            var customer = _customerService.GetCustomerById(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            try
            {
                _customerService.UpdateCustomer(customer);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(customer);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _customerService.DeleteCustomer(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
