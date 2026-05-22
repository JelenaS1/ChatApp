namespace ChatApp.Models.ViewModels
{
    public class ChatViewModel
    {
        public int BrojKorisnika { get; set; }
        public List<ChatKorisnikViewModel> Korisnici { get; set; } = new List<ChatKorisnikViewModel>();

        public string UlogovaniKorisnikId { get; set; }
    }
}
