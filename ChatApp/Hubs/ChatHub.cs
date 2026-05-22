using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task PosaljiPoruku(string primalacId, string sadrzaj)
        {
            var posiljalacId = Context.UserIdentifier;

            if (string.IsNullOrEmpty(primalacId) || string.IsNullOrEmpty(posiljalacId) || string.IsNullOrEmpty(sadrzaj))
            {
                return;
            }

            var novaPoruka = new Poruka
            {
                PosiljalacId = posiljalacId,
                PrimalacId = primalacId,
                Sadrzaj = sadrzaj,
                DatumSlanja = DateTime.UtcNow
            };

            _context.Poruke.Add(novaPoruka);
            await _context.SaveChangesAsync();

            var datumSlanja = novaPoruka.DatumSlanja.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

            await Clients.User(primalacId).SendAsync("PrimiPoruku", posiljalacId, primalacId, sadrzaj, datumSlanja);

            await Clients.User(posiljalacId).SendAsync("PrimiPoruku", posiljalacId, primalacId, sadrzaj, datumSlanja);
        }
    }
}
