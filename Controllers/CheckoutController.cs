using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Extension;
using WebShop.Helpper;
using WebShop.Models;
using WebShop.ModelViews;

namespace WebShop.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly webshopContext _context;
        public INotyfService _notyfService { get; }


        public CheckoutController(webshopContext context, INotyfService notyfService)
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

        //GET: Checkout/Index
        [Route("checkout.html", Name = "Checkout")]
        public IActionResult Index(string returnUrl = null)
        {
            //lay gio hang ra de xu ly
            var cart = HttpContext.Session.Get<List<CartItem>>("GioHang");
            var taikhoanID = HttpContext.Session.GetString("CustomerId");
            
            // Lay thong tin ma giam gia da ap dung
            var appliedCoupon = HttpContext.Session.Get<Coupon>("AppliedCoupon");
            double discount = 0;
            if (appliedCoupon != null && cart != null)
            {
                double total = cart.Sum(x => x.TotalMoney);
                if (appliedCoupon.DiscountPercent > 0)
                {
                    discount = total * appliedCoupon.DiscountPercent / 100.0;
                }
                else if (appliedCoupon.DiscountAmount.HasValue)
                {
                    discount = (double)appliedCoupon.DiscountAmount.Value;
                }
                if (discount > total) discount = total;
            }
            
            MuaHangVM model = new MuaHangVM();
            if (taikhoanID != null)
            {
                var khachhang = _context.Customers.AsNoTracking().SingleOrDefault(x => x.CustomerId == Convert.ToInt32(taikhoanID));
                model.CustomerId = khachhang.CustomerId;
                model.FullName = khachhang.FullName;
                model.Email = khachhang.Email;
                model.Phone = khachhang.Phone;
                model.Address = khachhang.Address;

            }
            ViewData["lsTinhThanh"] = new SelectList(_context.Locations.Where(x => x.Levels == 1).OrderBy(x => x.Type).ToList(), "LocationId", "Name");
            ViewBag.GioHang = cart;
            ViewBag.AppliedCoupon = appliedCoupon;
            ViewBag.CouponDiscount = discount;
            ViewBag.CartTotal = (cart?.Sum(x => x.TotalMoney) ?? 0) - discount;
            return View(model);
        }

        [HttpPost]
        [Route("checkout.html", Name = "Checkout")]
        public IActionResult Index(MuaHangVM muaHang)
        {
            //lay gio hang ra de xu ly
            var cart = HttpContext.Session.Get<List<CartItem>>("GioHang");
            var taikhoanID = HttpContext.Session.GetString("CustomerId");
            
            if (taikhoanID != null)
            {
                var khachhang = _context.Customers.AsNoTracking().SingleOrDefault(x => x.CustomerId == Convert.ToInt32(taikhoanID));
                muaHang.CustomerId = khachhang.CustomerId;
                if(string.IsNullOrEmpty(muaHang.FullName))
                    muaHang.FullName = khachhang.FullName;
                if(string.IsNullOrEmpty(muaHang.Email))
                    muaHang.Email = khachhang.Email;
                if(string.IsNullOrEmpty(muaHang.Phone))
                    muaHang.Phone = khachhang.Phone;
                if(string.IsNullOrEmpty(muaHang.Address))
                    muaHang.Address = khachhang.Address;

                //khachhang.LocationId = muaHang.TinhThanh;
                //khachhang.District = muaHang.QuanHuyen;
                //khachhang.Ward = muaHang.PhuongXa;
                khachhang.Address = muaHang.Address;

                _context.Update(khachhang);
                _context.SaveChanges();
            }
            try
            {
                // Debug: Kiểm tra validation errors
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                        .ToList();
                    
                    foreach (var error in errors)
                    {
                        _notyfService.Error($"Lỗi {error.Field}: {string.Join(", ", error.Errors)}");
                    }
                    
                    ViewData["lsTinhThanh"] = new SelectList(_context.Locations.Where(x => x.Levels == 1).OrderBy(x => x.Type).ToList(), "LocationId", "Name");
                    ViewBag.GioHang = cart;
                    return View(muaHang);
                }
                
                if (ModelState.IsValid)
                {
                    // Kiểm tra giỏ hàng
                    if (cart == null || cart.Count == 0)
                    {
                        _notyfService.Error("Giỏ hàng trống, vui lòng thêm sản phẩm trước khi thanh toán");
                        return RedirectToAction("Index", "ShoppingCart");
                    }
                    
                    //khoi tao don hang
                    
                    // Kiểm tra customer ID
                    if (muaHang.CustomerId <= 0)
                    {
                        _notyfService.Error("Vui lòng đăng nhập để tiếp tục thanh toán");
                        return RedirectToAction("Login", "Accounts");
                    }
                    
                    Order donhang = new Order();
                    donhang.CustomerId = muaHang.CustomerId;
                    donhang.Address = muaHang.Address;
                    //donhang.LocationID = muaHang.TinhThanh;
                    //donhang.District = muaHang.QuanHuyen;
                    //donhang.Ward = muaHang.PhuongXa;

                    donhang.OrderDate = DateTime.Now;
                    donhang.TransactStatusId = 1; //don hang moi            
                    donhang.Deleted = false;
                    donhang.Paid = false;
                    donhang.Note = Utilities.StripHTML(muaHang.Note);
                    
                    // Tính tổng tiền có áp dụng mã giảm giá
                    var appliedCoupon = HttpContext.Session.Get<Coupon>("AppliedCoupon");
                    double cartTotal = cart.Sum(x => x.TotalMoney);
                    double discount = 0;
                    
                    if (appliedCoupon != null)
                    {
                        if (appliedCoupon.DiscountPercent > 0)
                        {
                            discount = cartTotal * appliedCoupon.DiscountPercent / 100.0;
                        }
                        else if (appliedCoupon.DiscountAmount.HasValue)
                        {
                            discount = (double)appliedCoupon.DiscountAmount.Value;
                        }
                        if (discount > cartTotal) discount = cartTotal;
                        
                        // Cập nhật số lần sử dụng coupon
                        var couponToUpdate = _context.Coupons.Find(appliedCoupon.Id);
                        if (couponToUpdate != null)
                        {
                            couponToUpdate.Used += 1;
                            _context.Update(couponToUpdate);
                        }
                    }
                    
                    donhang.TotalMoney = Convert.ToInt32(cartTotal - discount);
                    _context.Add(donhang);
                    _context.SaveChanges();

                    //Tao danh sach don hang
                    foreach (var item in cart)
                    {
                        OrderDetail orderDetail = new OrderDetail();
                        orderDetail.OrderId = donhang.OrderId;
                        orderDetail.ProductId = item.Product.ProductID;
                        orderDetail.Amount = item.Amount;
                        orderDetail.Total = donhang.TotalMoney;
                        orderDetail.Price = item.Product.Price;
                        orderDetail.ShipDate = DateTime.Now;
                        _context.Add(orderDetail);
                    }
                    _context.SaveChanges();
                    //Clear cart and applied coupon
                    HttpContext.Session.Remove("GioHang");
                    HttpContext.Session.Remove("AppliedCoupon");
                    _notyfService.Success("Đơn hàng đặt thành công");
                    //cap nhat thong tin khach hang
                    return RedirectToAction("Success");
                }
            }
            catch
            {
                // Thêm lại thông tin mã giảm giá khi có lỗi
                var appliedCoupon = HttpContext.Session.Get<Coupon>("AppliedCoupon");
                double discount = 0;
                if (appliedCoupon != null && cart != null)
                {
                    double total = cart.Sum(x => x.TotalMoney);
                    if (appliedCoupon.DiscountPercent > 0)
                    {
                        discount = total * appliedCoupon.DiscountPercent / 100.0;
                    }
                    else if (appliedCoupon.DiscountAmount.HasValue)
                    {
                        discount = (double)appliedCoupon.DiscountAmount.Value;
                    }
                    if (discount > total) discount = total;
                }
                
                ViewData["lsTinhThanh"] = new SelectList(_context.Locations.Where(x => x.Levels == 1).OrderBy(x => x.Type).ToList(), "LocationId", "Name");
                ViewBag.GioHang = cart;
                ViewBag.AppliedCoupon = appliedCoupon;
                ViewBag.CouponDiscount = discount;
                ViewBag.CartTotal = (cart?.Sum(x => x.TotalMoney) ?? 0) - discount;
                return View(muaHang);
            }
            
            // Thêm lại thông tin mã giảm giá cho trường hợp ModelState không valid
            var appliedCouponFinal = HttpContext.Session.Get<Coupon>("AppliedCoupon");
            double discountFinal = 0;
            if (appliedCouponFinal != null && cart != null)
            {
                double total = cart.Sum(x => x.TotalMoney);
                if (appliedCouponFinal.DiscountPercent > 0)
                {
                    discountFinal = total * appliedCouponFinal.DiscountPercent / 100.0;
                }
                else if (appliedCouponFinal.DiscountAmount.HasValue)
                {
                    discountFinal = (double)appliedCouponFinal.DiscountAmount.Value;
                }
                if (discountFinal > total) discountFinal = total;
            }
            
            ViewData["lsTinhThanh"] = new SelectList(_context.Locations.Where(x => x.Levels == 1).OrderBy(x => x.Type).ToList(), "LocationId", "Name");
            ViewBag.GioHang = cart;
            ViewBag.AppliedCoupon = appliedCouponFinal;
            ViewBag.CouponDiscount = discountFinal;
            ViewBag.CartTotal = (cart?.Sum(x => x.TotalMoney) ?? 0) - discountFinal;
            return View(muaHang);
        }

        [Route("dat-hang-thanh-cong.html", Name = "Success")]
        public IActionResult Success()
        {
            try
            {
                var taikhoanID = HttpContext.Session.GetString("CustomerId");
                if (string.IsNullOrEmpty(taikhoanID))
                {
                    return RedirectToAction("Login", "Accounts", new { returnUrl = "/dat-hang-thanh-cong.html" });
                }
                var khachhang = _context.Customers.AsNoTracking().SingleOrDefault(x => x.CustomerId == Convert.ToInt32(taikhoanID));
                var donhang = _context.Orders.Where(x => x.CustomerId == Convert.ToInt32(taikhoanID)).OrderByDescending(x => x.OrderDate);
                MuaHangSuccessVM successVM = new MuaHangSuccessVM();
                successVM.FullName = khachhang.FullName;

                successVM.Phone = khachhang.Phone;
                successVM.Address = khachhang.Address;

                return View(successVM);

            }
            catch
            {
                return View();
            }
        }
    }
}
