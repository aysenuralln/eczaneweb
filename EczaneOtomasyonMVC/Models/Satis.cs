namespace EczaneOtomasyonMVC.Models
{
    public class Satis
    {
        public int SatisID { get; set; }
        public int IlacID { get; set; }
        public Ilac? Ilac { get; set; }

        public int KullaniciID { get; set; }
        public Kullanici? Kullanici { get; set; }

        public int Adet { get; set; }

        public DateTime Tarih { get; set; }

    }
}
