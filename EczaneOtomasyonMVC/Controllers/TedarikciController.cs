using Microsoft.AspNetCore.Mvc;
using EczaneOtomasyonMVC.Models;
using System.Linq;

namespace EczaneOtomasyonMVC.Controllers
{
    public class TedarikciController : Controller
    {
        private readonly EczaneDbContext _context;
        public TedarikciController(EczaneDbContext context)
        {
            _context = context;
        }
        public IActionResult Index() {
            if (HttpContext.Session.GetString("Rol") != "Yönetici")
                return RedirectToAction("Login", "Kullanici");

            var tedarikciler = _context.Tedarikciler.ToList();
            return View(tedarikciler);
        }
    }
}
