using System.ComponentModel.DataAnnotations;
namespace EczaneOtomasyonMVC.Models
{
    public class Kullanici
    {
        [Key]
        public int KullaniciID { get; set; }

        //[Required]
        public string? AdSoyad { get; set; }

       // [Required]
        public string KullaniciAdi { get; set; }

        //[Required]
        public string Sifre { get; set; }
        public string Rol { get; set; }
    }
}
