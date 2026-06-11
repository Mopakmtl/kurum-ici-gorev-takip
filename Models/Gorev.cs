using System.ComponentModel.DataAnnotations;

namespace KurumIciGorev.Models
{
    public class Gorev
    {
        public int Id { get; set; }

        [Required]
        public string Baslik { get; set; }

        [Required]
        public string Icerik { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [Required]
        public DateTime SonTeslimTarihi { get; set; }

        [Required]
        public string Durum { get; set; } = "Yapilacak";

        public int AtayanPersonelId { get; set; }
        public int AtananPersonelId { get; set; }

        public Personel? AtayanPersonel { get; set; }
        public Personel? AtananPersonel { get; set; }
    }
}
