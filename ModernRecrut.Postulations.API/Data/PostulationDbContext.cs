using Microsoft.EntityFrameworkCore;
using ModernRecrut.Postulations.API.Models;

namespace ModernRecrut.Postulations.API.Data
{
    public class PostulationDbContext : DbContext
    {
        public PostulationDbContext(
        DbContextOptions<PostulationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Postulation> Postulations { get; set; }

        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Postulation>()
                .HasKey(p => p.ID);

            modelBuilder.Entity<Note>()
                .HasKey(n => n.ID);

            modelBuilder.Entity<Postulation>()
                .HasOne(p => p.Note)
                .WithOne(n => n.Postulation)
                .HasForeignKey<Note>(n => n.PostulationID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
