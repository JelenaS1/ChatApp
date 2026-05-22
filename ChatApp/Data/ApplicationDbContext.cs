using ChatApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<Korisnik>(options)
    {
        public DbSet<Poruka> Poruke { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Poruka>()
                .HasOne(p => p.Posiljalac)
                .WithMany()
                .HasForeignKey(p => p.PosiljalacId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Poruka>()
                .HasOne(p => p.Primalac)
                .WithMany()
                .HasForeignKey(p => p.PrimalacId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
