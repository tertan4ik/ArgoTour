using ArgoTour.Wpf.Entities;

namespace ArgoTour.Wpf.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Tours
        if (!db.Tours.Any())
        {
            db.Tours.AddRange(
                new Tour
                {
                    Title = "Тур в Италию",
                    Country = "Италия",
                    City = "Рим",
                    StartDate = DateTime.Today.AddDays(10),
                    EndDate = DateTime.Today.AddDays(17),
                    Price = 120000,
                    Description = "Классический тур"
                },
                new Tour
                {
                    Title = "Тур во Францию",
                    Country = "Франция",
                    City = "Париж",
                    StartDate = DateTime.Today.AddDays(20),
                    EndDate = DateTime.Today.AddDays(27),
                    Price = 135000,
                    Description = "Экскурсии и музеи"
                }
            );
            db.SaveChanges();
        }

        // Hotels
        if (!db.Hotels.Any())
        {
            db.Hotels.AddRange(
                new Hotel { Name = "Hotel Roma", Country = "Италия", City = "Рим", Address = "Via Roma 1" },
                new Hotel { Name = "Paris Central", Country = "Франция", City = "Париж", Address = "Rue de Paris 10" }
            );
            db.SaveChanges();
        }

        // Rooms
        if (!db.Rooms.Any())
        {
            var h1 = db.Hotels.First();
            var h2 = db.Hotels.Skip(1).First();

            db.Rooms.AddRange(
                new Room { HotelId = h1.Id, RoomNumber = "101", Seats = 2, PricePerNight = 9000 },
                new Room { HotelId = h1.Id, RoomNumber = "102", Seats = 3, PricePerNight = 11500 },
                new Room { HotelId = h2.Id, RoomNumber = "201", Seats = 2, PricePerNight = 11000 }
            );
            db.SaveChanges();
        }

        // Employees
        if (!db.Employees.Any())
        {
            db.Employees.AddRange(
                new Employee { FullName = "Иванов Иван", Position = "Менеджер" },
                new Employee { FullName = "Петров Петр", Position = "Менеджер" }
            );
            db.SaveChanges();
        }

        // Clients
        if (!db.Clients.Any())
        {
            db.Clients.AddRange(
                new Client { FullName = "Сидорова Анна", Phone = "+79990000001", Email = "anna@example.com" },
                new Client { FullName = "Кузнецов Олег", Phone = "+79990000002", Email = "oleg@example.com" }
            );
            db.SaveChanges();
        }
    }
}
