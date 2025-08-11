using Microsoft.EntityFrameworkCore;
using VeterinaryClinicAPI.Models;

namespace VeterinaryClinicAPI.Data
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
            : base(options) { }

        public DbSet<VetDoctor> VetDoctors { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<PetProfile> PetProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.VetDoctor)
                .WithMany(v => v.Pets)
                .HasForeignKey(p => p.VetDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Profile)
                .WithOne(pp => pp.Pet)
                .HasForeignKey<PetProfile>(pp => pp.PetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}