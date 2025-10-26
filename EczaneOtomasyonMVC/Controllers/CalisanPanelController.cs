using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EczaneOtomasyonMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace EczaneOtomasyonMVC.Controllers
{
    public class CalisanPanelController : Controller
    {
        private readonly EczaneDbContext _context;

        public CalisanPanelController(EczaneDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("Rol") != "Çalışan")
            {
                return RedirectToAction("Login", "Kullanici");
            }

           
            var ilaclar = await _context.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Tedarikci)
                .ToListAsync();

            
            return View(ilaclar);
        }
    }
}
