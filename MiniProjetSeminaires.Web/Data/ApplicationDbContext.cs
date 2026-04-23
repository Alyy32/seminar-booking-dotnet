using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Models;

namespace MiniProjetSeminaires.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Seminaire> Seminaires => Set<Seminaire>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Universitaire> Universitaires => Set<Universitaire>();
    public DbSet<Industriel> Industriels => Set<Industriel>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();
    public DbSet<Specialite> Specialites => Set<Specialite>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Participant>()
            .HasDiscriminator<string>("TypeParticipant")
            .HasValue<Universitaire>("Universitaire")
            .HasValue<Industriel>("Industriel");

        builder.Entity<Inscription>()
            .HasIndex(i => new { i.SeminaireCode, i.ParticipantId })
            .IsUnique();

        builder.Entity<Inscription>()
            .HasOne(i => i.Seminaire)
            .WithMany(s => s.Inscriptions)
            .HasForeignKey(i => i.SeminaireCode)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Inscription>()
            .HasOne(i => i.Participant)
            .WithMany(p => p.Inscriptions)
            .HasForeignKey(i => i.ParticipantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Universitaire>()
            .HasOne(u => u.Specialite)
            .WithMany(s => s.Universitaires)
            .HasForeignKey(u => u.SpecialiteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
