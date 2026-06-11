using System.ComponentModel.DataAnnotations;

namespace KurumIciGorev.Models
{
    public class Departman
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public ICollection<Personel> Personeller { get; set; } = new List<Personel>();
    }
}
