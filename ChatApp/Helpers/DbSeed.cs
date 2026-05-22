using Microsoft.AspNetCore.Identity;
using ChatApp.Models;

namespace ChatApp.Helpers
{
    public static class DbSeed
    {
        public static async Task DodajKorisnike(IServiceProvider service)
        {
            var userManager = service.GetService<UserManager<Korisnik>>();

            await DodajKorisnika(userManager,
                "marko@gmail.com",
                "Marko",
                "Marko123@");

            await DodajKorisnika(userManager,
                "ana@gmail.com",
                "Ana",
                "Ana123@");

        }

        private static async Task DodajKorisnika(
            UserManager<Korisnik> userManager,
            string email,
            string korisnickoIme,
            string password)
        {

            var korisnik_db = await userManager.FindByEmailAsync(email);

            if (korisnik_db == null)
            {
                var korisnik = new Korisnik
                {
                    UserName = email,
                    Email = email,
                    KorisnickoIme = korisnickoIme,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                };

                await userManager.CreateAsync(korisnik, password);
            }
        }
    }
}
