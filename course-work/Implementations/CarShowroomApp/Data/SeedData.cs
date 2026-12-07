using System;
using System.Linq;
using System.Threading.Tasks;
using CarShowroomApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CarShowroomApp.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            foreach (var role in new[] { "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string adminEmail = "admin@cars.local";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            const string userEmail = "user@cars.local";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var user = new IdentityUser { UserName = userEmail, Email = userEmail, EmailConfirmed = true };
                await userManager.CreateAsync(user, "User123!");
                await userManager.AddToRoleAsync(user, "User");
            }

            if (!context.Showrooms.Any())
            {
                var s1 = new Showroom
                {
                    Name = "Автосалон Премиум Пловдив",
                    City = "Пловдив",
                    AreaSqMeters = 1200.5,
                    ParkingCapacity = 60,
                    OpenedAt = new DateTime(2018, 4, 15)
                };
                var s2 = new Showroom
                {
                    Name = "София Ауто Център",
                    City = "София",
                    AreaSqMeters = 2400.0,
                    ParkingCapacity = 120,
                    OpenedAt = new DateTime(2020, 9, 1)
                };
                context.Showrooms.AddRange(s1, s2);
                await context.SaveChangesAsync();

                var cars = new[]
                {
                    new Car { ShowroomId = s1.Id, Vin = "WBA12345678900001", MakeAndModel = "BMW 320d", Color = "Черен", Price = 42500, MileageKm = 48000, ManufacturedDate = new DateTime(2021, 5, 10) },
                    new Car { ShowroomId = s1.Id, Vin = "WAU12345678900002", MakeAndModel = "Audi A4 Avant", Color = "Сив", Price = 38900, MileageKm = 62000, ManufacturedDate = new DateTime(2020, 11, 20) },
                    new Car { ShowroomId = s2.Id, Vin = "WDD12345678900003", MakeAndModel = "Mercedes C220", Color = "Бял", Price = 46000, MileageKm = 35000, ManufacturedDate = new DateTime(2022, 3, 14) },
                    new Car { ShowroomId = s2.Id, Vin = "JTD12345678900004", MakeAndModel = "Toyota RAV4 Hybrid", Color = "Син", Price = 51200, MileageKm = 21000, ManufacturedDate = new DateTime(2023, 1, 8) },
                    new Car { ShowroomId = s1.Id, Vin = "WVW12345678900005", MakeAndModel = "VW Tiguan R-Line", Color = "Черен", Price = 44000, MileageKm = 54000, ManufacturedDate = new DateTime(2021, 8, 25) },
                    new Car { ShowroomId = s2.Id, Vin = "TMB12345678900006", MakeAndModel = "Skoda Octavia RS", Color = "Зелен", Price = 36500, MileageKm = 41000, ManufacturedDate = new DateTime(2022, 6, 12) }
                };
                context.Cars.AddRange(cars);
                await context.SaveChangesAsync();

                context.Sales.Add(new Sale
                {
                    CarId = cars[0].Id,
                    ContractNumber = "CNT-2026-001",
                    BuyerName = "Иван Петров",
                    Notes = "Плащане по банков път",
                    FinalPrice = 41800,
                    WarrantyMonths = 24,
                    SaleDate = DateTime.Today.AddDays(-3)
                });
                await context.SaveChangesAsync();
            }
        }
    }
}