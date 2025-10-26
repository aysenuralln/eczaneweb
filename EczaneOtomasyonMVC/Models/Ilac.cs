using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EczaneOtomasyonMVC.Models
{
    public class Ilac
    {
        [Key]
        public int IlacID { get; set; }

       // [Required(ErrorMessage = "İlaç adı boş bırakılamaz.")]
        public string IlacAdi { get; set; }

        //[Required(ErrorMessage = "Barkod boş bırakılamaz.")]
        public string? Barkod { get; set; }

        //[Required(ErrorMessage = "Kategori seçilmelidir.")]
        [ForeignKey("Kategori")]
        public int? KategoriID { get; set; }

        //[Required(ErrorMessage = "Tedarikçi seçilmelidir.")]
        [ForeignKey("Tedarikci")]
        public int? TedarikciID { get; set; }

       // [Required(ErrorMessage = "Adet bilgisi girilmelidir.")]
        [Range(1, int.MaxValue, ErrorMessage = "Adet en az 1 olmalıdır.")]
        public int Adet { get; set; }

       // [Required(ErrorMessage = "Kritik adet bilgisi girilmelidir.")]
        [Range(0, int.MaxValue, ErrorMessage = "Kritik adet sıfır veya daha büyük olmalıdır.")]
        public int KritikAdet { get; set; }

       // [Required(ErrorMessage = "Son tüketim tarihi seçilmelidir.")]
        [DataType(DataType.Date)]
        public DateTime SonTuketim { get; set; }

        // Navigation Properties
        public virtual Kategori? Kategori { get; set; }
        public virtual Tedarikci? Tedarikci { get; set; }
    }
}
