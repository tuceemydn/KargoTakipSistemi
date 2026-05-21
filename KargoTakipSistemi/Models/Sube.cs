using System.ComponentModel.DataAnnotations;

namespace KargoTakipSistemi.Models
{
    public class Sube
    {
        [Key] // Bu alanın birincil anahtar (Primary Key) olduğunu belirtir.
        public int SubeId { get; set; }

        [Required(ErrorMessage = "Şube adı boş bırakılamaz.")] // Boş geçilemez alan
        public string SubeAdi { get; set; }

        [Required(ErrorMessage = "Şehir alanı boş bırakılamaz.")]
        public string Sehir { get; set; }

        public string Adres { get; set; }

        // İlişki: Bir şubede birden fazla kargo bulunabilir.
        public ICollection<Kargo>? Kargolar { get; set; }
    }
}