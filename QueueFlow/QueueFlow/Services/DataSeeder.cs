using QueueFlow.Model;

namespace QueueFlow.Services
{
    // puni bazu pocetnim podacima (admin nalog i nekoliko usluga) pri prvom pokretanju
    public static class DataSeeder
    {
        public static void Seed(AuthService auth, ServiceRepository services)
        {
            if (!auth.EmailExists("admin@queueflow.com"))
            {
                auth.CreateUser("Administrator", "admin@queueflow.com", "admin123", Roles.Admin);
                Console.WriteLine("Kreiran admin nalog: admin@queueflow.com / admin123");
            }

            if (services.GetAll().Count == 0)
            {
                services.Create(new Service { Name = "Overa semestra", Description = "Overa upisanog semestra", AvgMinutes = 5, IsActive = true });
                services.Create(new Service { Name = "Prijava ispita", Description = "Prijava ispita u roku", AvgMinutes = 4, IsActive = true });
                services.Create(new Service { Name = "Izdavanje potvrda", Description = "Potvrde o statusu studenta", AvgMinutes = 3, IsActive = true });
                services.Create(new Service { Name = "Ostala administrativna pitanja", Description = "Sve ostalo", AvgMinutes = 8, IsActive = true });
                Console.WriteLine("Kreirane pocetne usluge.");
            }
        }
    }
}
