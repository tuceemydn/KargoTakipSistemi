using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KargoTakipSistemi.Models
{
    public class Kargo
    {
        [Key]
        public int KargoId { get; set; }

        [Required(ErrorMessage = "Takip numarası boş bırakılamaz.")]
        public string TakipNumarasi { get; set; }

        [Required(ErrorMessage = "Gönderici bilgisi boş bırakılamaz.")]
        public string Gonderici { get; set; }

        [Required(ErrorMessage = "Alıcı bilgisi boş bırakılamaz.")]
        public string Alici { get; set; }

        // Dış Anahtar (Foreign Key) - Şube tablosu ile ilişki kuruyoruz
        public int SubeId { get; set; }

        [ForeignKey("SubeId")]
        public Sube? Sube { get; set; }

        // İlişki: Bir kargonun birden fazla geçmiş durum kaydı olabilir.
        public ICollection<DurumKayiti>? DurumKayitlari { get; set; }
    }
}