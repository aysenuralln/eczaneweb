using EczaneOtomasyonMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace EczaneOtomasyonMVC.Controllers
{
    public class YoneticiPanelController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol") != "Yönetici")
            {
                return RedirectToAction("Login", "Kullanici");
            }

            return View();
        }
    } 
}
