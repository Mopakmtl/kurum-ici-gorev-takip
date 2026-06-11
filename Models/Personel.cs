using System.ComponentModel.DataAnnotations;

namespace KurumIciGorev.Models
{
    public class Personel
    {
        public int Id { get; set; }

        [Required]
        public string AdSoyad { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Sifre { get; set; }

        public string Unvan { get; set; }

        public int DepartmanId { get; set; }

        public Departman? Departman { get; set; }

        public ICollection<Gorev> AtananGorevler { get; set; } = new List<Gorev>();
        public ICollection<Gorev> AtayanGorevler { get; set; } = new List<Gorev>();
    }
}
