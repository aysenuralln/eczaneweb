using Microsoft.AspNetCore.Mvc;
using EczaneOtomasyonMVC.Models;
using System.Linq;
using Microsoft.AspNetCore.Http; 

namespace EczaneOtomasyonMVC.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly EczaneDbContext _context;

        public KullaniciController(EczaneDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Kullanici kullanici)
        {
            
            var girisYapan = _context.Kullanicilar
                .FirstOrDefault(k => k.KullaniciAdi == kullanici.KullaniciAdi && k.Sifre == kullanici.Sifre);

            if (girisYapan != null)
            {
                // Giriş başarılı - bilgileri session'a koy
                HttpContext.Session.SetString("KullaniciAdi", girisYapan.KullaniciAdi);
                HttpContext.Session.SetString("AdSoyad", girisYapan.AdSoyad);
                HttpContext.Session.SetString("Rol", girisYapan.Rol); 

                
                if (girisYapan.Rol == "Yönetici")
                    return RedirectToAction("Index", "YoneticiPanel");
                else
                    return RedirectToAction("Index", "CalisanPanel");
            }

           
            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); 
            return RedirectToAction("Login");

        }
        // Yalnızca yöneticilerin görebileceği kullanıcı listesi
        public IActionResult Liste()
        {
            if (HttpContext.Session.GetString("Rol") != "Yönetici")
            {
                return RedirectToAction("Login");
            }

            var kullanicilar = _context.Kullanicilar.ToList();
            return View(kullanicilar);
        }
        public IActionResult Index()
        {
            var kullanicilar = _context.Kullanicilar.ToList();
            return View(kullanicilar);
        }
        // GET: Kullanici/Create
        public IActionResult Create()
        {
            return View(); // Kullanici/Create.cshtml dosyasını açar
        }

        // POST: Kullanici/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                _context.Kullanicilar.Add(kullanici);
                _context.SaveChanges();
                return RedirectToAction("Index"); // Kayıt sonrası listeye git
            }
            return View(kullanici);
        }



    }
}
