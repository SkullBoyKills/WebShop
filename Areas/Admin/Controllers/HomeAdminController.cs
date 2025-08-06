using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Areas.Admin.Models;
using WebShop.Models;

namespace WebShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeAdminController : Controller
    {
        private readonly webshopContext _context;
        public INotyfService _notifyService { get; }
        public HomeAdminController(webshopContext context, INotyfService notifyService)
        {
            _context = context;
            _notifyService = notifyService;
        }

        //[Route("adminindex.html", Name = "AdminIndex")]
        [Authorize]
        public IActionResult Index()
        {
            try 
            {
                DashBoardViewModel model = new DashBoardViewModel();
                
                // Số liệu cơ bản
                model.tongdh = _context.Orders.Count().ToString();
                model.tongdhchuaduyet = _context.Orders.Count(x => x.TransactStatusId == 2).ToString();
                model.tongnguoidung = _context.Customers.Count().ToString();
                model.tongsp = _context.Products.Count().ToString();
                
                // Kiểm tra xem có đơn hàng hoàn thành không
                var completedOrdersCount = _context.Orders.Count(x => x.TransactStatusId == 1);
                
                decimal totalRevenue = 0;
                List<decimal> weeklyRevenues = new List<decimal>();
                List<object> categorySales = new List<object>();
                
                if (completedOrdersCount > 0)
                {
                    // Có dữ liệu thực - tính tổng doanh thu thực từ OrderDetails
                    totalRevenue = _context.OrderDetails
                        .Include(od => od.Order)
                        .Where(od => od.Order.TransactStatusId == 1)
                        .Sum(od => (decimal?)(od.Amount * od.Quantity)) ?? 0;
                        
                    // Tính doanh thu theo tuần trong tháng hiện tại
                    var currentMonth = DateTime.Now.Month;
                    var currentYear = DateTime.Now.Year;
                    
                    for (int week = 1; week <= 4; week++)
                    {
                        var startDate = new DateTime(currentYear, currentMonth, (week - 1) * 7 + 1);
                        var endDate = startDate.AddDays(6);
                        
                        var weekRevenue = _context.OrderDetails
                            .Include(od => od.Order)
                            .Where(od => od.Order.TransactStatusId == 1 && 
                                       od.Order.OrderDate >= startDate && 
                                       od.Order.OrderDate <= endDate)
                            .Sum(od => (decimal?)(od.Amount * od.Quantity)) ?? 0;
                            
                        weeklyRevenues.Add(weekRevenue);
                    }
                    
                    // Lấy thống kê bán hàng theo danh mục
                    try
                    {
                        categorySales = (from od in _context.OrderDetails
                                       join o in _context.Orders on od.OrderId equals o.OrderId
                                       join p in _context.Products on od.ProductId equals p.ProductID
                                       join c in _context.Categories on p.CatID equals c.CatID
                                       where o.TransactStatusId == 1 && od.Quantity.HasValue && od.Amount.HasValue
                                       group od by c.CatName into g
                                       select new {
                                           CategoryName = g.Key ?? "Không xác định",
                                           TotalQuantity = g.Sum(od => od.Quantity ?? 0),
                                           TotalAmount = g.Sum(od => (od.Amount ?? 0) * (od.Quantity ?? 0))
                                       })
                                       .Where(x => x.TotalQuantity > 0)
                                       .OrderByDescending(x => x.TotalQuantity)
                                       .Take(6)
                                       .Cast<object>()
                                       .ToList();
                    }
                    catch
                    {
                        categorySales = new List<object>();
                    }
                }
                else
                {
                    // Không có dữ liệu thực - sử dụng dữ liệu demo
                    totalRevenue = 15485000;
                    weeklyRevenues = new List<decimal> { 3500000, 4200000, 3800000, 3985000 };
                    categorySales = new List<object> 
                    { 
                        new { CategoryName = "Áo sơ mi", TotalQuantity = 45, TotalAmount = 4500000 },
                        new { CategoryName = "Quần jean", TotalQuantity = 38, TotalAmount = 3800000 },
                        new { CategoryName = "Áo thun", TotalQuantity = 52, TotalAmount = 2600000 },
                        new { CategoryName = "Váy", TotalQuantity = 29, TotalAmount = 3200000 },
                        new { CategoryName = "Áo khoác", TotalQuantity = 21, TotalAmount = 2800000 }
                    };
                }
                
                // Truyền dữ liệu vào ViewBag
                ViewBag.TotalRevenue = totalRevenue;
                ViewBag.WeeklyRevenues = weeklyRevenues;
                ViewBag.CategorySales = categorySales;
                
                // Tính MaxSales một cách an toàn
                var maxSales = 1;
                try
                {
                    if (categorySales.Any())
                    {
                        maxSales = categorySales.Cast<dynamic>().Max(x => (int)(x.TotalQuantity ?? 0));
                        if (maxSales == 0) maxSales = 52; // Sử dụng giá trị demo
                    }
                }
                catch
                {
                    maxSales = 52;
                }
                ViewBag.MaxSales = maxSales;
                
                // Thêm thông báo
                if (completedOrdersCount > 0)
                {
                    _notifyService.Success($"Dashboard hiển thị dữ liệu thực từ {completedOrdersCount} đơn hàng hoàn thành");
                }
                else
                {
                    _notifyService.Success("Hiển thị dữ liệu demo - chưa có đơn hàng hoàn thành trong hệ thống");
                }
                
                return View(model);
            }
            catch (Exception ex)
            {
                _notifyService.Error("Có lỗi xảy ra khi tải dữ liệu dashboard");
                // Fallback với dữ liệu mặc định
                DashBoardViewModel model = new DashBoardViewModel();
                model.tongdh = "0";
                model.tongdhchuaduyet = "0";
                model.tongnguoidung = "0";
                model.tongsp = "0";
                return View(model);
            }
        }

        public IActionResult menu()
        {
           
            return View();
        }

    }
}
