using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class Poruka
    {
        public int Id { get; set; }

        [Required]
        public string PosiljalacId { get; set; }

        [ForeignKey(nameof(PosiljalacId))]
        public Korisnik Posiljalac { get; set; }

        [Required]
        public string PrimalacId { get; set; }

        [ForeignKey(nameof(PrimalacId))]
        public Korisnik Primalac { get; set; }

        [Required]
        public string Sadrzaj { get; set; }

        public DateTime DatumSlanja { get; set; } = DateTime.UtcNow;
    }
}
