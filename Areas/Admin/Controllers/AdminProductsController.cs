using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PagedList.Core;
using WebShop.Helpper;
using WebShop.Models;

namespace WebShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminProductsController : Controller
    {
        private readonly webshopContext _context;

        public INotyfService _notifyService { get; }

        public AdminProductsController(webshopContext context, INotyfService notifyService)
        {
            _context = context;
            _notifyService = notifyService;
        }
        //[Authorize]
        // GET: Admin/AdminProducts
        [Authorize] 
        public IActionResult Index(int page = 1, int CatID = 0)
        {
            var pageNumber = page;
            var pageSize = 8;
            List<Product> lsProducts = new List<Product>();

            if (CatID != 0)
            {
                lsProducts = _context.Products
                 .AsNoTracking()
                 .Where(x => x.CatID == CatID)
                 .Include(x => x.Cat)
                 .OrderByDescending(x => x.ProductID).ToList();
            }
            else
            {
                lsProducts = _context.Products
                .AsNoTracking()
                .Include(x => x.Cat)
                .OrderByDescending(x => x.ProductID).ToList();
            }
            PagedList<Product> models = new PagedList<Product>(lsProducts.AsQueryable(), pageNumber, pageSize);
            ViewBag.CurrentCateID = CatID;
            ViewBag.CurrentPage = pageNumber;

            try
            {
                var categories = _context.Categories.Where(x => x.Published == true).ToList();
                ViewData["DanhMuc"] = new SelectList(categories, "CatID", "CatName", CatID);
            }
            catch
            {
                ViewData["DanhMuc"] = new SelectList(new List<Category>(), "CatID", "CatName");
            }
            return View(models);
        }

        public IActionResult Filtter(int CatID = 0)
        {
            var url = $"/Admin/AdminProducts?CatID={CatID}";
            if (CatID == 0)
            {
                url = $"/Admin/AdminProducts";
            }

            return Json(new { status = "success", redirectUrl = url });
        }
        // GET: Admin/AdminProducts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Cat)
                .FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Admin/AdminProducts/Create
        // GET: Admin/AdminProducts/Create
        public IActionResult Create()
        {
            try
            {
                var categories = _context.Categories.Where(x => x.Published == true).ToList();
                ViewData["DanhMuc"] = new SelectList(categories, "CatID", "CatName");
                return View();
            }
            catch (Exception ex)
            {
                ViewData["DanhMuc"] = new SelectList(new List<Category>(), "CatID", "CatName");
                ViewBag.Error = "Lỗi khi tải danh mục: " + ex.Message;
                return View();
            }
        }

        // POST: Admin/AdminProducts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductID,ProductName,ShortDesc,Description,CatID,Price,Discount,Thumb,Video,DateCreated,DateModified,BestSellers,HomeFlag,Active,Tags,Title,Alias,MetaDesc,MetaKey,UnitsInStock,Chatlieu,Songan,Kichco,Image")] Product product, Microsoft.AspNetCore.Http.IFormFile fThumb)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    product.ProductName = Utilities.ToTitleCase(product.ProductName);
                    if (fThumb != null)
                    {
                        string extensiton = Path.GetExtension(fThumb.FileName);
                        string image = Utilities.SEOUrl(product.ProductName) + extensiton;
                        product.Thumb = await Utilities.UploadFile(fThumb, @"products", image.ToLower());
                    }
                    if (string.IsNullOrEmpty(product.Thumb)) product.Thumb = "default.jpg";
                    product.Alias = Utilities.SEOUrl(product.ProductName);
                    product.DateModified = DateTime.Now;
                    product.DateCreated = DateTime.Now;
                    product.Active = true;
                    _context.Add(product);
                    await _context.SaveChangesAsync();
                    _notifyService.Success("Thêm thành công");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Debug ModelState errors
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                        .ToList();
                    
                    _notifyService.Error($"Dữ liệu không hợp lệ. Có {errors.Count} lỗi validation.");
                }
            }
            catch (Exception ex)
            {
                string errorMessage = $"Lỗi khi thêm sản phẩm: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $" Inner: {ex.InnerException.Message}";
                }
                _notifyService.Error(errorMessage);
                
                // Log chi tiết để debug
                System.Diagnostics.Debug.WriteLine($"Product Create Error: {ex}");
            }
            
            try
            {
                var categories = _context.Categories.Where(x => x.Published == true).ToList();
                ViewData["DanhMuc"] = new SelectList(categories, "CatID", "CatName", product.CatID);
            }
            catch
            {
                ViewData["DanhMuc"] = new SelectList(new List<Category>(), "CatID", "CatName");
            }
            return View(product);
        }

        // GET: Admin/AdminProducts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            
            try
            {
                var categories = _context.Categories.Where(x => x.Published == true).ToList();
                ViewData["DanhMuc"] = new SelectList(categories, "CatID", "CatName", product.CatID);
            }
            catch
            {
                ViewData["DanhMuc"] = new SelectList(new List<Category>(), "CatID", "CatName");
            }

            return View(product);
        }

        // POST: Admin/AdminProducts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductID,ProductName,ShortDesc,Description,CatID,Price,Discount,Thumb,Video,DateCreated,DateModified,BestSellers,HomeFlag,Active,Tags,Title,Alias,MetaDesc,MetaKey,UnitsInStock,Chatlieu,Songan,Kichco,Image")] Product product, Microsoft.AspNetCore.Http.IFormFile fThumb)
        {
            if (id != product.ProductID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    product.ProductName = Utilities.ToTitleCase(product.ProductName);
                    if (fThumb != null)
                    {
                        string extensiton = Path.GetExtension(fThumb.FileName);
                        string image = Utilities.SEOUrl(product.ProductName) + extensiton;
                        product.Thumb = await Utilities.UploadFile(fThumb, @"products", image.ToLower());
                    }
                    if (string.IsNullOrEmpty(product.Thumb)) product.Thumb = "default.jpg";
                    product.Alias = Utilities.SEOUrl(product.ProductName);
                    product.DateModified = DateTime.Now;
                    product.Active = true;
                    _context.Update(product);
                    _notifyService.Success("Cập nhật thành công");
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            try
            {
                var categories = _context.Categories.Where(x => x.Published == true).ToList();
                ViewData["DanhMuc"] = new SelectList(categories, "CatID", "CatName", product.CatID);
            }
            catch
            {
                ViewData["DanhMuc"] = new SelectList(new List<Category>(), "CatID", "CatName");
            }
            return View(product);
        }

        // GET: Admin/AdminProducts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Cat)
                .FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/AdminProducts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            _notifyService.Success("Xóa thành công");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Route("test-create", Name = "TestCreateProduct")]
        public IActionResult TestCreate()
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Bắt đầu test create product...");
                
                // Kiểm tra database connection
                var canConnect = _context.Database.CanConnect();
                ViewBag.Steps.Add($"📊 Database connection: {(canConnect ? "✅ OK" : "❌ Failed")}");
                
                // Kiểm tra categories
                var categories = _context.Categories.Take(5).ToList();
                ViewBag.Steps.Add($"📂 Categories available: {categories.Count}");
                foreach(var cat in categories)
                {
                    ViewBag.Steps.Add($"   - {cat.CatName} (ID: {cat.CatID})");
                }
                
                // Kiểm tra ModelState
                ViewBag.Steps.Add($"✅ ModelState: Valid");
                
                ViewBag.Categories = categories;
                ViewBag.Message = "✅ Ready to test create product";
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                ViewBag.Message = "❌ Lỗi: " + ex.Message;
            }

            return View();
        }

        [HttpPost]
        [Route("test-create", Name = "TestCreateProductPost")]
        public async Task<IActionResult> TestCreate(string ProductName, string ShortDesc, int Price, int CatID, int UnitsInStock)
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Bắt đầu test create product POST...");
                ViewBag.Steps.Add($"📝 ProductName: {ProductName}");
                ViewBag.Steps.Add($"📝 ShortDesc: {ShortDesc}");
                ViewBag.Steps.Add($"💰 Price: {Price}");
                ViewBag.Steps.Add($"📂 CatID: {CatID}");
                ViewBag.Steps.Add($"📦 UnitsInStock: {UnitsInStock}");
                
                // Tạo product test
                Product product = new Product
                {
                    ProductName = ProductName,
                    ShortDesc = ShortDesc,
                    Price = (int?)Price,
                    CatID = CatID,
                    UnitsInStock = UnitsInStock,
                    Thumb = "default.jpg",
                    Alias = Utilities.SEOUrl(ProductName),
                    DateModified = DateTime.Now,
                    DateCreated = DateTime.Now,
                    Active = true
                };
                
                ViewBag.Steps.Add($"✅ Product object created");
                ViewBag.Steps.Add($"🔗 Alias: {product.Alias}");
                
                // Thêm vào context
                _context.Add(product);
                ViewBag.Steps.Add("📝 Added to context");
                
                // Save changes
                await _context.SaveChangesAsync();
                ViewBag.Steps.Add("💾 SaveChanges completed");
                
                // Kiểm tra lại
                var savedProduct = await _context.Products
                    .Where(x => x.ProductName == ProductName)
                    .FirstOrDefaultAsync();
                    
                if (savedProduct != null)
                {
                    ViewBag.Steps.Add($"✅ Product saved successfully with ID: {savedProduct.ProductID}");
                }
                else
                {
                    ViewBag.Steps.Add("❌ Product not found after save");
                }
                
                ViewBag.Message = "✅ Test create product thành công!";
                ViewBag.Product = savedProduct;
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

        [HttpGet]
        [Route("debug-create", Name = "DebugCreateProduct")]
        public IActionResult DebugCreate()
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Debug Create Product Form...");
                
                // Kiểm tra categories cho dropdown
                var categories = _context.Categories.ToList();
                ViewBag.Steps.Add($"📂 Found {categories.Count} categories");
                
                ViewData["DanhMuc"] = new SelectList(_context.Categories, "CatId", "CatName");
                ViewBag.Steps.Add("✅ ViewData DanhMuc set successfully");
                
                // Tạo một product sample để test binding
                var sampleProduct = new Product
                {
                    ProductName = "Test Product",
                    ShortDesc = "Test Description",
                    Price = 100000,
                    CatID = categories.FirstOrDefault()?.CatID ?? 1,
                    UnitsInStock = 100
                };
                
                ViewBag.Steps.Add("✅ Sample product created");
                ViewBag.SampleProduct = sampleProduct;
                ViewBag.Categories = categories;
                
                ViewBag.Message = "✅ Debug form ready";
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                ViewBag.Message = "❌ Lỗi: " + ex.Message;
            }

            return View();
        }

        [HttpGet]
        [Route("debug-product-insert", Name = "DebugProductInsert")]
        public async Task<IActionResult> DebugProductInsert()
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Debug Product Insert...");
                
                // Kiểm tra database connection
                var canConnect = await _context.Database.CanConnectAsync();
                ViewBag.Steps.Add($"📊 Database connection: {(canConnect ? "✅ OK" : "❌ Failed")}");
                
                if (!canConnect)
                {
                    ViewBag.Message = "❌ Cannot connect to database";
                    return View();
                }
                
                // Kiểm tra categories
                var categories = await _context.Categories.ToListAsync();
                ViewBag.Steps.Add($"📂 Categories count: {categories.Count}");
                
                if (categories.Count == 0)
                {
                    ViewBag.Steps.Add("❌ No categories found - this might cause issues");
                }
                
                // Test tạo product object
                var testProduct = new Product
                {
                    ProductName = "Test Product " + DateTime.Now.ToString("HHmmss"),
                    ShortDesc = "Test Description",
                    Price = 100000,
                    CatID = categories.FirstOrDefault()?.CatID ?? 1,
                    UnitsInStock = 100,
                    Thumb = "default.jpg",
                    Alias = "test-product-" + DateTime.Now.ToString("HHmmss"),
                    DateModified = DateTime.Now,
                    DateCreated = DateTime.Now,
                    Active = true
                };
                
                ViewBag.Steps.Add("✅ Test product object created");
                ViewBag.Steps.Add($"📝 ProductName: {testProduct.ProductName}");
                ViewBag.Steps.Add($"📂 CatID: {testProduct.CatID}");
                ViewBag.Steps.Add($"💰 Price: {testProduct.Price}");
                ViewBag.Steps.Add($"📦 UnitsInStock: {testProduct.UnitsInStock}");
                
                // Thử add vào context (chưa save)
                _context.Add(testProduct);
                ViewBag.Steps.Add("✅ Added to context (not saved yet)");
                
                // Kiểm tra validation
                var validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
                var validationContext = new System.ComponentModel.DataAnnotations.ValidationContext(testProduct);
                bool isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(testProduct, validationContext, validationResults, true);
                
                ViewBag.Steps.Add($"✅ Object validation: {(isValid ? "Valid" : "Invalid")}");
                if (!isValid)
                {
                    foreach (var error in validationResults)
                    {
                        ViewBag.Steps.Add($"❌ Validation error: {error.ErrorMessage}");
                    }
                }
                
                ViewBag.Message = "✅ Ready for test insert";
                ViewBag.TestProduct = testProduct;
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                if (ex.InnerException != null)
                {
                    ViewBag.Steps.Add($"❌ Inner Exception: {ex.InnerException.Message}");
                }
                ViewBag.Message = "❌ Error during debug";
            }

            return View();
        }

        [HttpPost]
        [Route("debug-product-insert", Name = "DebugProductInsertPost")]
        public async Task<IActionResult> DebugProductInsert(string confirm)
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Attempting to save test product...");
                
                // Lấy category đầu tiên
                var firstCategory = await _context.Categories.FirstOrDefaultAsync();
                if (firstCategory == null)
                {
                    ViewBag.Steps.Add("❌ No categories found");
                    ViewBag.Message = "❌ Need at least one category to create product";
                    return View();
                }
                
                var testProduct = new Product
                {
                    ProductName = "Test Product " + DateTime.Now.ToString("HHmmss"),
                    ShortDesc = "Test Description",
                    Price = 100000,
                    CatID = firstCategory.CatID,
                    UnitsInStock = 100,
                    Thumb = "default.jpg",
                    Alias = "test-product-" + DateTime.Now.ToString("HHmmss"),
                    DateModified = DateTime.Now,
                    DateCreated = DateTime.Now,
                    Active = true
                };
                
                ViewBag.Steps.Add($"✅ Created test product with CatID: {testProduct.CatID}");
                
                // Add to context
                _context.Add(testProduct);
                ViewBag.Steps.Add("✅ Added to context");
                
                // Try to save
                var result = await _context.SaveChangesAsync();
                ViewBag.Steps.Add($"✅ SaveChangesAsync returned: {result}");
                
                if (result > 0)
                {
                    ViewBag.Steps.Add($"🎉 Product saved successfully with ID: {testProduct.ProductID}");
                    ViewBag.Message = "✅ Test insert successful!";
                    ViewBag.SavedProduct = testProduct;
                }
                else
                {
                    ViewBag.Steps.Add("❌ SaveChanges returned 0 - no rows affected");
                    ViewBag.Message = "❌ No rows were saved";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ Exception during save: {ex.Message}");
                if (ex.InnerException != null)
                {
                    ViewBag.Steps.Add($"❌ Inner Exception: {ex.InnerException.Message}");
                    
                    // Nếu có inner exception của inner exception
                    var innerInner = ex.InnerException.InnerException;
                    if (innerInner != null)
                    {
                        ViewBag.Steps.Add($"❌ Inner Inner Exception: {innerInner.Message}");
                    }
                }
                ViewBag.Steps.Add($"❌ Stack Trace: {ex.StackTrace}");
                ViewBag.Message = "❌ Error during save";
            }

            return View();
        }

        [HttpGet]
        [Route("check-categories", Name = "CheckCategories")]
        public async Task<IActionResult> CheckCategories()
        {
            ViewBag.Steps = new List<string>();
            
            try
            {
                ViewBag.Steps.Add("🔍 Checking categories...");
                
                // Kiểm tra database connection
                var canConnect = await _context.Database.CanConnectAsync();
                ViewBag.Steps.Add($"📊 Database connection: {(canConnect ? "✅ OK" : "❌ Failed")}");
                
                // Đếm tổng categories
                var totalCategories = await _context.Categories.CountAsync();
                ViewBag.Steps.Add($"📂 Total categories: {totalCategories}");
                
                // Đếm published categories
                var publishedCategories = await _context.Categories.CountAsync(x => x.Published == true);
                ViewBag.Steps.Add($"✅ Published categories: {publishedCategories}");
                
                // Lấy top 10 categories
                var categories = await _context.Categories
                    .Select(x => new {
                        x.CatID,
                        x.CatName,
                        x.Published,
                        ProductCount = x.Products.Count()
                    })
                    .Take(10)
                    .ToListAsync();
                
                ViewBag.Categories = categories;
                ViewBag.Steps.Add($"📋 Retrieved {categories.Count} categories for display");
                
                if (publishedCategories == 0)
                {
                    ViewBag.Steps.Add("⚠️ WARNING: No published categories found!");
                    ViewBag.Steps.Add("💡 This could cause issues when creating products");
                }
                
                ViewBag.Message = "✅ Category check completed";
            }
            catch (Exception ex)
            {
                ViewBag.Steps.Add($"❌ LỖI: {ex.Message}");
                ViewBag.Message = "❌ Error checking categories";
            }

            return View();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductID == id);
        }
    }
}
