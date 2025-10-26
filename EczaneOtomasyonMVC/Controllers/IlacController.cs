using Microsoft.AspNetCore.Mvc;
using EczaneOtomasyonMVC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;

namespace EczaneOtomasyonMVC.Controllers
{
    public class IlacController : Controller
    {
        private readonly EczaneDbContext _context;

        public IlacController(EczaneDbContext context)
        {
            _context = context;
        }

        // İlaç listesi
        public async Task<IActionResult> Index(string arama)
        {
            var ilaclar = _context.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Tedarikci)
                 .AsQueryable();
            if (!string.IsNullOrEmpty(arama))
            {
                ilaclar = ilaclar.Where(i =>
                    i.IlacAdi.Contains(arama) ||
                    i.Kategori.KategoriAdi.Contains(arama) ||
                    i.Tedarikci.TedarikciAdi.Contains(arama));
            }

            return View(await ilaclar.ToListAsync());
        }

        // İlaç ekleme formu (GET)
        public IActionResult Create()
        {
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "KategoriID", "KategoriAdi");
            ViewBag.Tedarikciler = new SelectList(_context.Tedarikciler, "TedarikciID", "TedarikciAdi");
            return View();
        }

        // İlaç ekleme işlemi (POST)
        [HttpPost]
        public async Task<IActionResult> Create(Ilac ilac)
        {
            TempData["Hata"] = $"KategoriID: {ilac.KategoriID}, TedarikciID: {ilac.TedarikciID}";
            TempData["Hata"] = "POST action'a girildi!";
           
            if (!ModelState.IsValid)
            {
                // ModelState hatalarını TempData ile gösterelim
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                TempData["Hata"] = "ModelState geçersiz: " + errors;

                ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "KategoriID", "KategoriAdi");
                ViewBag.Tedarikciler = new SelectList(_context.Tedarikciler, "TedarikciID", "TedarikciAdi");
                return View(ilac);
            }

            // Kayıt işlemi
            try
            {
                _context.Add(ilac);
                await _context.SaveChangesAsync();
                TempData["Hata"] = "Kayıt başarılı!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Hata"] = "Kayıt sırasında hata: " + ex.Message;
                ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "KategoriID", "KategoriAdi");
                ViewBag.Tedarikciler = new SelectList(_context.Tedarikciler, "TedarikciID", "TedarikciAdi");
                return View(ilac);
            }
        }

        // İlaç düzenleme formu (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ilac = await _context.Ilaclar.FindAsync(id);
            if (ilac == null) return NotFound();

            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "KategoriID", "KategoriAdi", ilac.KategoriID);
            ViewBag.Tedarikciler = new SelectList(_context.Tedarikciler, "TedarikciID", "TedarikciAdi", ilac.TedarikciID);
            return View(ilac);
        }

        // İlaç düzenleme işlemi (POST)
        [HttpPost]
        public async Task<IActionResult> Edit( Ilac ilac)
        {

            if (ModelState.IsValid)
            {
                _context.Update(ilac);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "KategoriID", "KategoriAdi", ilac.KategoriID);
            ViewBag.Tedarikciler = new SelectList(_context.Tedarikciler, "TedarikciID", "TedarikciAdi", ilac.TedarikciID);
            return View(ilac);
        }

        // Silme onay sayfası (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ilac = await _context.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Tedarikci)
                .FirstOrDefaultAsync(i => i.IlacID == id);

            if (ilac == null) return NotFound();

            return View(ilac);
        }

        // Silme işlemi (POST)
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ilac = await _context.Ilaclar.FindAsync(id);
            if (ilac != null)
            {
                _context.Ilaclar.Remove(ilac);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // Detayları görüntüleme
        public IActionResult Details(int id)
        {
            var ilac = _context.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Tedarikci)
                .FirstOrDefault(i => i.IlacID == id);

            if (ilac == null) return NotFound();

            return View(ilac);
        }

        // Kritik stoktaki ilaçlar
        public IActionResult KritikStok()
        {
            var kritikIlaclar = _context.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Tedarikci)
                .Where(i => i.Adet < i.KritikAdet)
                .ToList();

            return View(kritikIlaclar);
        }
    }
}
