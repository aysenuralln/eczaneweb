using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EczaneOtomasyonMVC.Models;
using System.Linq;

namespace EczaneOtomasyonMVC.Controllers
{
    public class KategoriController : Controller
    {
        private readonly EczaneDbContext _context;

        public KategoriController(EczaneDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
          if (HttpContext.Session.GetString("Rol") != "Yönetici")
                return RedirectToAction("Kullanici","Login");

          var kategoriler = _context.Kategoriler.ToList();
            return View(kategoriler);
        }
    }
}
