using EczaneOtomasyonMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Reflection.Metadata.Ecma335;

namespace EczaneOtomasyonMVC.Controllers
{
    public class SatisController : Controller
    {
        private readonly EczaneDbContext _context;

        public SatisController(EczaneDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var satislar = _context.Satislar
                .Include(s => s.Ilac)
                .Include(s => s.Kullanici)
                .ToList();

            return View(satislar);
        }

        [HttpGet]
        public IActionResult YeniSatis()
        {
            ViewBag.Ilaclar = new SelectList(_context.Ilaclar, "IlacID", "IlacAdi");
            ViewBag.Kullanicilar = new SelectList(_context.Kullanicilar, "KullaniciID", "AdSoyad");
            return View();
        }

        [HttpPost]
        public IActionResult YeniSatis(Satis satis)
        {
            if (ModelState.IsValid)
            {
                // İlgili ilacı veritabanından çek
                var ilac = _context.Ilaclar.FirstOrDefault(i => i.IlacID == satis.IlacID);

                if (ilac == null)
                {
                    TempData["Hata"] = "İlaç bulunamadı.";
                    return RedirectToAction("YeniSatis");
                }

                if (ilac.Adet < satis.Adet)
                {
                    TempData["Hata"] = "Yeterli stok yok.";
                    return RedirectToAction("YeniSatis");
                }

                // Adeti düş
                ilac.Adet -= satis.Adet;
                _context.Ilaclar.Update(ilac);

                // Satış tarihini ayarla ve kaydet
                satis.Tarih = DateTime.Now;

                _context.Satislar.Add(satis);
                _context.SaveChanges();

                TempData["Basari"] = "Satış başarıyla eklendi.";
                return RedirectToAction("Index");
            }

            ViewBag.Ilaclar = new SelectList(_context.Ilaclar.ToList(), "IlacID", "IlacAdi");
            ViewBag.Kullanicilar = new SelectList(_context.Kullanicilar.ToList(), "KullaniciID", "AdSoyad");
            return View(satis);
        }

    }
}
