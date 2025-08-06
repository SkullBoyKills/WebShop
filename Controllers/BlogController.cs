using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PagedList.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Models;

namespace WebShop.Controllers
{
    public class BlogController : Controller
    {
        private readonly webshopContext _context;

        public BlogController(webshopContext context)
        {
            _context = context;
        }

        [Route("blog.html", Name = "Blog")]
        public IActionResult Index(int? page)
        {
            var pageNumber = page == null || page <= 0 ? 1 : page.Value;
            var pageSize = 10;
            var lsTinTuc = _context.TinTucs.AsNoTracking()
                .Where(x => x.Published == true)
                .OrderByDescending(x => x.CreatedDate);
            PagedList<TinTuc> models = new PagedList<TinTuc>(lsTinTuc, pageNumber, pageSize);
            ViewBag.CurrentPage = pageNumber;
            return View(models);
        }

        [Route("/blog/{alias}-{id}.html", Name = "BlogDetails")]
        public IActionResult Details(int id, string alias)
        {
            var tintuc = _context.TinTucs.AsNoTracking()
                .SingleOrDefault(x => x.PostId == id && x.Published == true);
            if (tintuc == null)
            {
                return RedirectToAction("Index");
            }

            // Tăng view count
            tintuc.Views = (tintuc.Views ?? 0) + 1;
            _context.Entry(tintuc).Property(x => x.Views).IsModified = true;
            _context.SaveChanges();

            return View(tintuc);
        }
    }
}
