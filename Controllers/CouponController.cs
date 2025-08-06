using Microsoft.AspNetCore.Mvc;
using System.Linq;
using WebShop.Models;

namespace WebShop.Controllers
{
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
            if (ModelState.IsValid)
            {
                _context.Coupons.Add(coupon);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(coupon);
        }
    }
}
