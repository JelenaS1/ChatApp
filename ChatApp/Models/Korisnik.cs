using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    public class Korisnik:IdentityUser
    {
        [StringLength(20,ErrorMessage ="Korisnicko ime moze da sadrzi najvise 20 karaktera")]
        public string? KorisnickoIme { get; set; }
        [StringLength(30, ErrorMessage = "Ime moze da sadrzi najvise 30 karaktera")]
        public string? Ime { get; set; }
        [StringLength(30, ErrorMessage = "Prezime moze da sadrzi najvise 30 karaktera")]
        public string? Prezime { get; set; }
        public DateTime DatumRegistracije { get; set; } = DateTime.UtcNow;
    }
}
