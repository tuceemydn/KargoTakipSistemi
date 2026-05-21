using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KargoTakipSistemi.Models
{
    public class DurumKayiti
    {
        [Key]
        public int KayitId { get; set; }

        [Required(ErrorMessage = "Tarih alanı zorunludur.")]
        public DateTime Tarih { get; set; } = DateTime.Now; // Varsayılan olarak şu anki zamanı alır

        [Required(ErrorMessage = "Durum açıklaması boş bırakılamaz.")]
        public string DurumAciklamasi { get; set; } // Örn: "Kargo teslim alındı", "Dağıtıma çıktı"

        // Dış Anahtar (Foreign Key) - Kargo tablosu ile ilişki kuruyoruz
        public int KargoId { get; set; }

        [ForeignKey("KargoId")]
        public Kargo? Kargo { get; set; }
    }
}