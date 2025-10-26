using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EczaneOtomasyonMVC.Models
{
    public class Tedarikci
    {
        [Key]
        public int TedarikciID { get; set; }

        //[Required]
        public string TedarikciAdi { get; set; }

        public string Telefon { get; set; }

        public string Adres { get; set; }

        public virtual ICollection<Ilac> Ilaclar { get; set; }
    }
}
