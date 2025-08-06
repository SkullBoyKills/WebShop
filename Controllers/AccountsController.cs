using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using WebShop.Extension;
using WebShop.Helpper;
using WebShop.Models;
using WebShop.ModelViews;

namespace WebShop.Controllers
{
    [Authorize]
    public class AccountsController : Controller
    {
        private readonly webshopContext _context;
        public INotyfService _notyfService { get; }


        public AccountsController(webshopContext context, INotyfService notyfService)
        {
            _context = context;
            _notyfService = notyfService;
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ValidatePhone(string Phone)
        {
            try
            {
                var khachhang = _context.Customers.AsNoTracking().SingleOrDefault(x => x.Phone.ToLower() == Phone);
                if (khachhang != null)
                    return Json(data: "Số điện thoại:" + Phone + "đã được sử dụng");
                return Json(data: true);

            }
            catch
            {
                return Json(data: true);
            }
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ValidateEmail(string Email)
        {
            try
            {
                var khachhang = _context.Customers.AsNoTracking().SingleOrDefault(x => x.Email.ToLower() == Email.ToLower());
                if (khachhang != null)
                    return Json(data: "Email:" + Email + "đã được sử dụng");
                return Json(data: true);

            }
            catch
            {
                return Json(data: true);
            }
        }

        [Route("tai-khoan-cua-toi.html", Name = "Dashboard")]
        public IActionResult Dashboard()
        {
            //var cart = HttpContext.Session.Get<List<CartItem>>("GioHang");
            var taikhoanID = HttpContext.Session.GetString("CustomerId");
            if (taikhoanID != null)
            {
                var khachhang = _context.Customers.AsNoTracking().SingleOrDefault(x => x.CustomerId == Convert.ToInt32(taikhoanID));
                if (khachhang != null)
                {
                    var lsDonHang = _context.Orders
                        .Include(x => x.TransactStatus)
                        .Include(x => x.Customer)
                        .AsNoTracking()
                        .Where(x => x.CustomerId == khachhang.CustomerId)
                        .OrderByDescending(x => x.OrderDate).ToList();
                    ViewBag.DonHang = lsDonHang;
                    return View(khachhang);
                }
            }
            //ViewBag.GioHang = cart;
            return RedirectToAction("Login");
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("dang-ky.html", Name = "DangKy")]
        public IActionResult DangKyTaiKhoan()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("dang-ky.html", Name = "DangKy")]
        public async Task<IActionResult> DangKyTaiKhoan(RegisterVM taikhoan)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string salt = Utilities.GetRandomKey();
                    Customer khachhang = new Customer
                    {
                        FullName = taikhoan.FullName,
                        Phone = taikhoan.Phone.Trim().ToLower(),
                        Email = taikhoan.Email.Trim().ToLower(),
                        Password = (taikhoan.Password + salt.Trim()).ToMD5(),
                        Active = true,
                        Salt = salt,
                        CreateDate = DateTime.Now

                    };
                    try
                    {
                        _context.Add(khachhang);
                        await _context.SaveChangesAsync();
                        //Luu Session Makh
                        HttpContext.Session.SetString("CustomerId", khachhang.CustomerId.ToString());
                        var taikhoanID = HttpContext.Session.GetString("CustomerId");
                        //Identity
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, khachhang.FullName),
                            new Claim("CustomerId", khachhang.CustomerId.ToString())
                        };
                        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Login");
                        ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                        await HttpContext.SignInAsync(claimsPrincipal);
                        _notyfService.Success("Đăng ký tài khoản thành công!");
                        return RedirectToAction("Dashboard", "Accounts");
                    }
                    catch (Exception ex)
                    {
                        _notyfService.Error("Lỗi lưu database: " + ex.Message);
                        return View(taikhoan);
                    }
                }
                else
                {
                    _notyfService.Error("Vui lòng kiểm tra lại thông tin đăng ký");
                    return View(taikhoan);
                }
            }
            catch (Exception ex)
            {
                _notyfService.Error("Lỗi hệ thống: " + ex.Message);
                return View(taikhoan);
            }
        }
        
        [AllowAnonymous]
        [Route("test-database", Name = "TestDatabase")]
        public IActionResult TestDatabase()
        {
            try
            {
                var customers = _context.Customers.Take(10).ToList();
                ViewBag.Customers = customers;
                ViewBag.Count = _context.Customers.Count();
                ViewBag.ConnectionTest = "Kết nối database thành công";
                ViewBag.DatabaseName = _context.Database.GetDbConnection().Database;
            }
            catch (Exception ex)
            {
                ViewBag.ConnectionTest = "Lỗi kết nối database: " + ex.Message;
                ViewBag.Customers = new List<Customer>();
                ViewBag.Count = 0;
            }
            return View();
        }
        
        [AllowAnonymous]
        [Route("test-insert", Name = "TestInsert")]
        public async Task<IActionResult> TestInsert()
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("1. Bắt đầu test insert");
                
                // Kiểm tra connection
                ViewBag.Steps.Add("2. Kiểm tra database connection...");
                var canConnect = await _context.Database.CanConnectAsync();
                ViewBag.Steps.Add($"3. Database connection: {(canConnect ? "✅ Thành công" : "❌ Thất bại")}");
                
                if (!canConnect)
                {
                    ViewBag.Message = "❌ Không thể kết nối database";
                    return View();
                }
                
                // Đếm số customer hiện tại
                ViewBag.Steps.Add("4. Đếm số customer hiện tại...");
                var currentCount = await _context.Customers.CountAsync();
                ViewBag.Steps.Add($"5. Số customer hiện tại: {currentCount}");
                
                // Tạo customer test
                ViewBag.Steps.Add("6. Tạo customer test...");
                var testCustomer = new Customer
                {
                    FullName = "Test User " + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
                    Email = "test" + DateTime.Now.ToString("yyyyMMddHHmmss") + "@test.com",
                    Phone = "0123456789",
                    Password = "test123".ToMD5(),
                    Salt = "testsalt",
                    Active = true,
                    CreateDate = DateTime.Now
                };
                ViewBag.Steps.Add("7. Customer object đã tạo");

                // Thêm vào context
                ViewBag.Steps.Add("8. Thêm customer vào context...");
                _context.Customers.Add(testCustomer);
                ViewBag.Steps.Add("9. Đã add vào context");
                
                // Save changes
                ViewBag.Steps.Add("10. Gọi SaveChangesAsync...");
                var result = await _context.SaveChangesAsync();
                ViewBag.Steps.Add($"11. SaveChanges result: {result} (số record affected)");
                
                // Kiểm tra ID được generate
                ViewBag.Steps.Add($"12. Customer ID sau khi save: {testCustomer.CustomerId}");
                
                // Đếm lại số customer
                ViewBag.Steps.Add("13. Đếm lại số customer...");
                var newCount = await _context.Customers.CountAsync();
                ViewBag.Steps.Add($"14. Số customer sau khi thêm: {newCount}");
                
                // Tìm customer vừa thêm
                ViewBag.Steps.Add("15. Tìm customer vừa thêm...");
                var foundCustomer = await _context.Customers.FirstOrDefaultAsync(x => x.CustomerId == testCustomer.CustomerId);
                ViewBag.Steps.Add($"16. Tìm thấy customer: {(foundCustomer != null ? "✅ Có" : "❌ Không")}");

                ViewBag.Message = "✅ Test hoàn thành!";
                ViewBag.Customer = testCustomer;
                ViewBag.CurrentCount = currentCount;
                ViewBag.NewCount = newCount;
                ViewBag.FoundCustomer = foundCustomer;
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                ViewBag.Message = "❌ Lỗi: " + ex.Message;
                ViewBag.InnerException = ex.InnerException?.Message;
                ViewBag.StackTrace = ex.StackTrace;
            }

            return View();
        }
        
        [AllowAnonymous]
        [Route("test-sql", Name = "TestSql")]
        public async Task<IActionResult> TestSql()
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("1. Test SQL trực tiếp");
                
                // Test connection
                var connectionString = _context.Database.GetConnectionString();
                ViewBag.Steps.Add($"2. Connection string: {connectionString}");
                
                // Thực hiện SQL trực tiếp
                var testEmail = "sqltest" + DateTime.Now.ToString("yyyyMMddHHmmss") + "@test.com";
                var testName = "SQL Test User " + DateTime.Now.ToString("HH:mm:ss");
                
                ViewBag.Steps.Add("3. Thực hiện SQL INSERT...");
                
                var result = await _context.Database.ExecuteSqlRawAsync(
                    "INSERT INTO Customers (FullName, Email, Phone, Password, Salt, Active, CreateDate) VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6})",
                    testName, testEmail, "0987654321", "sqltest".ToMD5(), "sqlsalt", true, DateTime.Now);
                
                ViewBag.Steps.Add($"4. SQL result: {result} rows affected");
                
                // Kiểm tra count
                var count = await _context.Customers.CountAsync();
                ViewBag.Steps.Add($"5. Tổng customers hiện tại: {count}");
                
                // Tìm customer vừa tạo
                var foundCustomer = await _context.Customers.FirstOrDefaultAsync(x => x.Email == testEmail);
                ViewBag.Steps.Add($"6. Tìm thấy customer: {(foundCustomer != null ? "✅ Có" : "❌ Không")}");
                
                ViewBag.Message = "✅ Test SQL hoàn thành!";
                ViewBag.TestEmail = testEmail;
                ViewBag.FoundCustomer = foundCustomer;
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                ViewBag.Message = "❌ Lỗi: " + ex.Message;
                ViewBag.InnerException = ex.InnerException?.Message;
            }

            return View();
        }
        
        [AllowAnonymous]
        [Route("check-active", Name = "CheckActive")]
        public async Task<IActionResult> CheckActive()
        {
            try
            {
                var customers = await _context.Customers
                    .Select(x => new { 
                        x.CustomerId, 
                        x.FullName, 
                        x.Email, 
                        x.Active, 
                        x.CreateDate 
                    })
                    .OrderByDescending(x => x.CreateDate)
                    .Take(20)
                    .ToListAsync();

                ViewBag.Customers = customers;
                ViewBag.TotalCustomers = await _context.Customers.CountAsync();
                ViewBag.ActiveCustomers = await _context.Customers.CountAsync(x => x.Active == true);
                ViewBag.InactiveCustomers = await _context.Customers.CountAsync(x => x.Active == false);
                ViewBag.Message = "✅ Kiểm tra Active status thành công!";
            }
            catch (Exception ex)
            {
                ViewBag.Message = "❌ Lỗi: " + ex.Message;
                ViewBag.Customers = new List<object>();
            }

            return View();
        }

        [AllowAnonymous]
        [Route("test-login", Name = "TestLogin")]
        public IActionResult TestLogin()
        {
            return View();
        }

        [AllowAnonymous]
        [Route("dang-nhap.html", Name = "DangNhap")]
        public IActionResult Login(string returnUrl = null)
        {
            var taikhoanID = HttpContext.Session.GetString("CustomerId");
            if (taikhoanID != null)
            {

                return RedirectToAction("Dashboard", "Accounts");

            }
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("dang-nhap.html", Name = "DangNhap")]
        public async Task<IActionResult> Login(LoginViewModel customer, string returnUrl = null)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool isEmail = Utilities.IsValidEmail(customer.UserName);
                    if (!isEmail) 
                    {
                        _notyfService.Error("Vui lòng nhập địa chỉ email hợp lệ");
                        return View(customer);
                    }
                    var khachhang = _context.Customers.AsNoTracking().SingleOrDefault(x => x.Email.Trim().ToLower() == customer.UserName.Trim().ToLower());
                    if (khachhang == null) 
                    {
                        _notyfService.Error("Email không tồn tại trong hệ thống");
                        return View(customer);
                    }
                    string pass = (customer.Password + khachhang.Salt.Trim()).ToMD5();
                    if (khachhang.Password != pass)
                    {
                        _notyfService.Error("Mật khẩu không chính xác");
                        return View(customer);
                    }
                    //kiem tra account co bi disable hay ko
                    if (khachhang.Active != true) 
                    {
                        _notyfService.Error("Tài khoản của bạn chưa được kích hoạt hoặc đã bị vô hiệu hóa. Vui lòng liên hệ quản trị viên.");
                        return View(customer);
                    }
                    //luu session Makh
                    HttpContext.Session.SetString("CustomerId", khachhang.CustomerId.ToString());
                    var taikhoanID = HttpContext.Session.GetString("CustomerId");
                    //Identity
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, khachhang.FullName),
                        new Claim("CustomerId", khachhang.CustomerId.ToString())
                    };
                    ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "login");
                    ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                    await HttpContext.SignInAsync(claimsPrincipal);
                    _notyfService.Success("Đăng nhập thành công");
                    return RedirectToAction("Dashboard", "Accounts");
                }
            }
            catch
            {
                _notyfService.Error("Có lỗi xảy ra trong quá trình đăng nhập. Vui lòng thử lại.");
                return View(customer);
            }
            return View(customer);
        }
        [HttpGet]
        [Route("dang-xuat.html", Name = "Logout")]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync();
            HttpContext.Session.Remove("CustomerId");
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            try
            {
                var taikhoanID = HttpContext.Session.GetString("CustomerId");
                if (taikhoanID == null)
                {
                    return RedirectToAction("Login", "Accounts");
                }
                if (ModelState.IsValid)
                {
                    var taikhoan = _context.Customers.Find(Convert.ToInt32(taikhoanID));
                    if (taikhoan == null) return RedirectToAction("Login", "Accounts");

                    var pass = (model.PasswordNow.Trim() + taikhoan.Salt.Trim()).ToMD5();
                    if (pass == taikhoan.Password)
                    {
                        string passnew = (model.Password.Trim() + taikhoan.Salt.Trim()).ToMD5();
                        taikhoan.Password = passnew;
                        _context.Update(taikhoan);
                        _context.SaveChanges();
                        _notyfService.Success("Thay mật khẩu thành công");
                        return RedirectToAction("Dashboard", "Accounts");
                    }
                }
                return RedirectToAction("Dashboard", "Accounts");
            }
            catch
            {
                _notyfService.Error("Thay mật khẩu không thành công");
                return RedirectToAction("Dashboard", "Accounts");
            }
        }

        [AllowAnonymous]
        [Route("test-active", Name = "TestActive")]
        public IActionResult TestActive()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("test-register", Name = "TestRegister")]
        public async Task<IActionResult> TestRegister(string FullName, string Email, string Phone, string Password)
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Bắt đầu test đăng ký...");
                
                // Tạo customer test
                string salt = Utilities.GetRandomKey();
                Customer testCustomer = new Customer
                {
                    FullName = FullName,
                    Phone = Phone.Trim().ToLower(),
                    Email = Email.Trim().ToLower(),
                    Password = (Password + salt.Trim()).ToMD5(),
                    Active = true,  // Explicitly set to true
                    Salt = salt,
                    CreateDate = DateTime.Now
                };
                
                ViewBag.Steps.Add($"👤 Tạo customer: {testCustomer.FullName}");
                ViewBag.Steps.Add($"📧 Email: {testCustomer.Email}");
                ViewBag.Steps.Add($"📱 Phone: {testCustomer.Phone}");
                ViewBag.Steps.Add($"✅ Active được set: {testCustomer.Active}");
                
                // Thêm vào context
                _context.Add(testCustomer);
                ViewBag.Steps.Add("📝 Đã add vào context");
                
                // Save changes
                await _context.SaveChangesAsync();
                ViewBag.Steps.Add("💾 Đã SaveChanges");
                
                // Kiểm tra lại từ database
                var savedCustomer = await _context.Customers
                    .Where(x => x.Email == testCustomer.Email)
                    .FirstOrDefaultAsync();
                    
                if (savedCustomer != null)
                {
                    ViewBag.Steps.Add($"✅ Customer đã lưu thành công với ID: {savedCustomer.CustomerId}");
                    ViewBag.Steps.Add($"✅ Active status trong DB: {savedCustomer.Active}");
                }
                else
                {
                    ViewBag.Steps.Add("❌ Không tìm thấy customer vừa lưu");
                }
                
                ViewBag.Message = "✅ Test đăng ký thành công!";
                ViewBag.Customer = savedCustomer;
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                ViewBag.Message = "❌ Lỗi: " + ex.Message;
                ViewBag.InnerException = ex.InnerException?.Message;
            }

            return View("TestActive");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("test-login", Name = "TestLogin")]
        public IActionResult TestLogin(string Email, string Password)
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Bắt đầu test đăng nhập...");
                ViewBag.Steps.Add($"📧 Email: {Email}");
                
                // Tìm customer
                var khachhang = _context.Customers.AsNoTracking()
                    .SingleOrDefault(x => x.Email.Trim().ToLower() == Email.Trim().ToLower());
                    
                if (khachhang == null) 
                {
                    ViewBag.Steps.Add("❌ Email không tồn tại trong hệ thống");
                    ViewBag.Message = "❌ Email không tồn tại";
                    return View("TestActive");
                }
                
                ViewBag.Steps.Add($"✅ Tìm thấy customer: {khachhang.FullName}");
                ViewBag.Steps.Add($"🆔 Customer ID: {khachhang.CustomerId}");
                ViewBag.Steps.Add($"🔑 Active status: {khachhang.Active}");
                
                // Kiểm tra password
                string pass = (Password + khachhang.Salt.Trim()).ToMD5();
                ViewBag.Steps.Add($"🔒 Password hash: {pass}");
                ViewBag.Steps.Add($"🔒 Stored hash: {khachhang.Password}");
                
                if (khachhang.Password != pass)
                {
                    ViewBag.Steps.Add("❌ Mật khẩu không chính xác");
                    ViewBag.Message = "❌ Mật khẩu không chính xác";
                    return View("TestActive");
                }
                
                ViewBag.Steps.Add("✅ Mật khẩu chính xác");
                
                // Kiểm tra Active status
                if (khachhang.Active != true) 
                {
                    ViewBag.Steps.Add($"❌ Tài khoản chưa được kích hoạt: Active = {khachhang.Active}");
                    ViewBag.Message = "❌ Tài khoản chưa được kích hoạt";
                    return View("TestActive");
                }
                
                ViewBag.Steps.Add("✅ Tài khoản đã được kích hoạt");
                ViewBag.Steps.Add("🎉 Đăng nhập thành công!");
                ViewBag.Message = "✅ Test đăng nhập thành công!";
                ViewBag.Customer = khachhang;
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                ViewBag.Message = "❌ Lỗi: " + ex.Message;
            }

            return View("TestActive");
        }

        //public List<CartItem> GioHang
        //{
        //    get
        //    {
        //        var gh = HttpContext.Session.Get<List<CartItem>>("GioHang");
        //        if (gh == default(List<CartItem>))
        //        {
        //            gh = new List<CartItem>();
        //        }
        //        return gh;
        //    }
        //}
    }
}
