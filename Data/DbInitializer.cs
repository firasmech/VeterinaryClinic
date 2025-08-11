using VeterinaryClinicAPI.Models;

namespace VeterinaryClinicAPI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ClinicDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.VetDoctors.Any()) return;

            var doctors = new VetDoctor[]
            {
                new VetDoctor { Name = "Dr. Sarah Johnson", Specialty = "Cardiology" },
                new VetDoctor { Name = "Dr. Michael Chen", Specialty = "Orthopedics" },
                new VetDoctor { Name = "Dr. Emily Rodriguez", Specialty = "Dermatology" }
            };
            context.VetDoctors.AddRange(doctors);
            context.SaveChanges();

            var pets = new Pet[]
            {
                new Pet { MicrochipId = "A123456", Name = "Max", Species = "Dog", VetDoctorId = 1 },
                new Pet { MicrochipId = "B789012", Name = "Whiskers", Species = "Cat", VetDoctorId = 2 },
                new Pet { MicrochipId = "C345678", Name = "Polly", Species = "Parrot", VetDoctorId = 3 },
                new Pet { MicrochipId = "D901234", Name = "Goldie", Species = "Fish", VetDoctorId = 1 }
            };
            context.Pets.AddRange(pets);
            context.SaveChanges();

            var profiles = new PetProfile[]
            {
                new PetProfile { PetId = 1, VetNotes = "Healthy weight, active. Annual checkup recommended." },
                new PetProfile { PetId = 2, VetNotes = "Requires dental cleaning next month." },
                new PetProfile { PetId = 3, VetNotes = "Feather condition improving with new diet." },
                new PetProfile { PetId = 4, VetNotes = "Water parameters stable. Continue current feeding regimen." }
            };
            context.PetProfiles.AddRange(profiles);
            context.SaveChanges();
        }
    }
}