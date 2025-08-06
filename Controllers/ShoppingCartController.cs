using AspNetCoreHero.ToastNotification.Abstractions;

using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Extension;
using WebShop.ModelViews;
using WebShop.Models;

namespace WebShop.Controllers
{
    public class ShoppingCartController : Controller
    {
        private readonly webshopContext _context;
        public INotyfService _notyfService { get; }


        public ShoppingCartController(webshopContext context, INotyfService notyfService)
        {
            _context = context;
            _notyfService = notyfService;
        }

        public List<CartItem> GioHang
        {
            get
            {
                var gh = HttpContext.Session.Get<List<CartItem>>("GioHang");
                if (gh == default(List<CartItem>))
                {
                    gh = new List<CartItem>();
                }
                return gh;
            }
        }

        public Coupon AppliedCoupon
        {
            get
            {
                return HttpContext.Session.Get<Coupon>("AppliedCoupon");
            }
            set
            {
                HttpContext.Session.Set("AppliedCoupon", value);
            }
        }

        [HttpPost]
        [Route("api/cart/add")]
        public IActionResult AddToCart(int productID, int? amount)
        {
            List<CartItem> gioHang = GioHang;
            try
            {
                //them sp vao gio hang
                CartItem item = GioHang.SingleOrDefault(p => p.Product.ProductID == productID);
                if (item != null)//da co --> capnhat so luong
                {
                    if (amount.HasValue)
                    {
                        item.Amount = amount.Value;
                    }
                    else
                    {
                        item.Amount++;
                    }

                }
                else
                {
                    Product hh = _context.Products.SingleOrDefault(p => p.ProductID == productID);
                    if (hh != null)
                    {
                        item = new CartItem
                        {
                            Amount = amount.HasValue ? amount.Value : 1,
                            Product = hh
                        };
                        gioHang.Add(item);//them vao gio
                    }
                    else
                    {
                        return Json(new { success = false, message = "Sản phẩm không tồn tại hoặc đã bị xóa." });
                    }
                }
                //luu lai Session
                HttpContext.Session.Set<List<CartItem>>("GioHang", gioHang);
                _notyfService.Success("Thêm sản phẩm thành công");
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

        [HttpPost]
        [Route("api/cart/update")]
        public IActionResult UpdateCart(int productId, int? amount)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("GioHang") ?? new List<CartItem>();

            var itemToUpdate = cart.SingleOrDefault(item => item.Product.ProductID == productId);
            if (itemToUpdate != null)
            {
                if (itemToUpdate != null && amount.HasValue)
                {
                    if (amount == 0)
                    {
                        cart.Remove(itemToUpdate);
                    }
                    itemToUpdate.Amount = amount.Value;
                }
            }

            HttpContext.Session.Set<List<CartItem>>("GioHang", cart);

            return Json(new { success = true });
        }


        [HttpPost]
        [Route("api/cart/remove")]
        public ActionResult Remove(int productID)
        {
            try
            {
                var cart = HttpContext.Session.Get<List<CartItem>>("GioHang") ?? new List<CartItem>();

                var itemToUpdate = cart.SingleOrDefault(item => item.Product.ProductID == productID);
                if (itemToUpdate != null)
                {
                    cart.Remove(itemToUpdate);
                }
                // luu lai session
                HttpContext.Session.Set<List<CartItem>>("GioHang", cart);
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false });
            }
        }
        [Route("cart.html", Name = "Cart")]
        public IActionResult Index()
        {
            // Pass applied coupon and discount to the view via ViewBag
            var cart = GioHang;
            var coupon = AppliedCoupon;
            double discount = 0;
            if (coupon != null)
            {
                double total = cart.Sum(x => x.TotalMoney);
                if (coupon.DiscountPercent > 0)
                {
                    discount = total * coupon.DiscountPercent / 100.0;
                }
                else if (coupon.DiscountAmount.HasValue)
                {
                    discount = (double)coupon.DiscountAmount.Value;
                }
                // Ensure discount does not exceed total
                if (discount > total) discount = total;
            }
            ViewBag.AppliedCoupon = coupon;
            ViewBag.CouponDiscount = discount;
            ViewBag.CartTotal = cart.Sum(x => x.TotalMoney) - discount;
            return View(cart);
        }

        [HttpPost]
        [Route("api/cart/applycoupon")]
        public IActionResult ApplyCoupon(string code)
        {
            if (string.IsNullOrEmpty(code))
                return Json(new { success = false, message = "Vui lòng nhập mã giảm giá." });

            var coupon = _context.Coupons.FirstOrDefault(c => c.Code == code && c.IsActive && c.StartDate <= DateTime.Now && c.EndDate >= DateTime.Now && c.UsageLimit > c.Used);
            if (coupon == null)
                return Json(new { success = false, message = "Mã giảm giá không hợp lệ hoặc đã hết hạn." });

            // Save coupon to session
            AppliedCoupon = coupon;

            // Calculate discount
            var cart = GioHang;
            double discount = 0;
            double total = cart.Sum(x => x.TotalMoney);
            if (coupon.DiscountPercent > 0)
            {
                discount = total * coupon.DiscountPercent / 100.0;
            }
            else if (coupon.DiscountAmount.HasValue)
            {
                discount = (double)coupon.DiscountAmount.Value;
            }
            if (discount > total) discount = total;

            return Json(new { success = true, discount = discount, code = coupon.Code, message = "Áp dụng mã giảm giá thành công!", newTotal = total - discount });
        }

        [HttpPost]
        [Route("api/cart/clear")]
        public IActionResult ClearCart()
        {
            try
            {
                HttpContext.Session.Remove("GioHang");
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

    }
}
