using BooksSpr2026_sec02.Data;
using BooksSpr2026_sec02.Models;
using BooksSpr2026_sec02.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BooksSpr2026_sec02.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Employee")]
    public class OrderController : Controller
    {
        private readonly BooksDbContext _dbContext;

        [BindProperty]
        public OrderVM orderVM { get; set; }

        public OrderController(BooksDbContext dbContext)
        {
            
            _dbContext = dbContext;

        }

        public IActionResult Index()
        {
            IEnumerable<Order> listOfOrders = _dbContext.Orders.Include(o => o.ApplicationUser);

            return View(listOfOrders);
        }

        public IActionResult Details(int id)
        {
            var order = _dbContext.Orders.Include(o => o.ApplicationUser).FirstOrDefault(o => o.OrderId == id);

            var orderDetails = _dbContext.OrderDetails.Where(od => od.OrderId == id).Include(od => od.Book).ToList();

            OrderVM orderVM = new OrderVM
            {
                Order = order,
                OrderDetails = orderDetails
            };

            return View(orderVM);
        }

        [HttpPost]
        public IActionResult UpdateOrderInformation()
        {
            Order orderFromDB = _dbContext.Orders.Find(orderVM.Order.OrderId);

                orderFromDB.CustomerName = orderVM.Order.CustomerName;

            orderFromDB.StreetAddress = orderVM.Order.StreetAddress;
            orderFromDB.City = orderVM.Order.City;
            orderFromDB.State = orderVM.Order.State;
            orderFromDB.PostalCode = orderVM.Order.PostalCode;
            orderFromDB.Phone = orderVM.Order.Phone;

            orderFromDB.Carrier = orderVM.Order.Carrier;
            orderFromDB.ShippingDate = orderVM.Order.ShippingDate;
            orderFromDB.TrackingNumber = orderVM.Order.TrackingNumber;

            _dbContext.Orders.Update(orderFromDB);
            _dbContext.SaveChanges();

            return RedirectToAction("Details", new { id = orderFromDB.OrderId });
        }

        [HttpPost]
        public IActionResult ProcessOrder()
        {
            Order order = _dbContext.Orders.Find(orderVM.Order.OrderId);

            order.OrderStatus = "Processing";

            order.ShippingDate = DateOnly.FromDateTime(DateTime.Now).AddDays(7);

            order.Carrier = "USPS";

            _dbContext.Orders.Update(order);

            _dbContext.SaveChanges();

            return RedirectToAction("Details", new { id = order.OrderId });
        }

        [HttpPost]
        public IActionResult CompleteOrder()
        {
            Order order = _dbContext.Orders.Find(orderVM.Order.OrderId);

            order.OrderStatus = "Shipped and Completed";

            order.ShippingDate = DateOnly.FromDateTime(DateTime.Now).AddDays(7);

            

            _dbContext.Orders.Update(order);

            _dbContext.SaveChanges();

            return RedirectToAction("Details", new { id = order.OrderId });
        }
    }
}
