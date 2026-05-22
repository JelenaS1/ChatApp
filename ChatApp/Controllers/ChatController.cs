using ChatApp.Data;
using ChatApp.Models;
using ChatApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace ChatApp.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly UserManager<Korisnik> _userManager;
        private readonly ApplicationDbContext _context;

        public ChatController(UserManager<Korisnik> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ulogovaniKorisnikId = _userManager.GetUserId(User);

            var korisnici = await _userManager.Users.Where(k => k.Id != ulogovaniKorisnikId).OrderBy(x => x.KorisnickoIme).ToListAsync();

            var korisniciVm = new List<ChatKorisnikViewModel>();

            foreach (var user in korisnici)
            {
                if (ulogovaniKorisnikId != user.Id)
                {
                    korisniciVm.Add(new ChatKorisnikViewModel
                    {
                        Id = user.Id,
                        Email = user.Email,
                        KorisnickoIme = user.KorisnickoIme
                    });
                }
            }

            var brojKorisnika = korisniciVm.Count;

            var model = new ChatViewModel
            {
                Korisnici = korisniciVm,
                BrojKorisnika = brojKorisnika,
                UlogovaniKorisnikId = ulogovaniKorisnikId
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> DohvatiIstorijuPoruka(string primalacId)
        {
            var ulogovaniKorisnikId = _userManager.GetUserId(User);

            var poruke = await _context.Poruke
                .Where(p =>
                    (p.PosiljalacId == ulogovaniKorisnikId && p.PrimalacId == primalacId) ||
                    (p.PosiljalacId == primalacId && p.PrimalacId == ulogovaniKorisnikId))
                .OrderBy(p => p.DatumSlanja)
                .Select(p => new { p.Id, p.Sadrzaj, p.PosiljalacId, DatumSlanja = p.DatumSlanja.ToString("dd.MM.yyyy HH:mm") })
                .ToListAsync();

            return Json(poruke);
        }
    }
}
