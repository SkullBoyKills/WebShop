using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using WebShop.Models;

namespace WebShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CouponController : Controller
    {
        private readonly webshopContext _context;
        public CouponController(webshopContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var coupons = _context.Coupons.ToList();
            return View(coupons);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Coupon coupon)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Kiểm tra mã coupon đã tồn tại chưa
                    var existingCoupon = _context.Coupons.FirstOrDefault(c => c.Code.ToLower() == coupon.Code.ToLower());
                    if (existingCoupon != null)
                    {
                        ModelState.AddModelError("Code", "Mã giảm giá đã tồn tại");
                        return View(coupon);
                    }

                    // Kiểm tra ngày hợp lệ
                    if (coupon.EndDate <= coupon.StartDate)
                    {
                        ModelState.AddModelError("EndDate", "Ngày kết thúc phải sau ngày bắt đầu");
                        return View(coupon);
                    }

                    // Set default values
                    coupon.Used = 0;
                    coupon.IsActive = true;

                    _context.Coupons.Add(coupon);
                    _context.SaveChanges();
                    
                    TempData["Success"] = "Thêm mã giảm giá thành công!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
            }
            
            return View(coupon);
        }
    }
}
