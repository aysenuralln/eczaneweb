using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EczaneOtomasyonMVC.Models
{
    public class Kategori
    {
        [Key]
        public int KategoriID { get; set; }

        //[Required]
        public string KategoriAdi { get; set; }

        public virtual ICollection<Ilac> Ilaclar { get; set; }
    }
}
