
using LostAndFound.Data.Context;
using LostAndFound.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LostAndFound.Data.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedCategoriesAsync(
            ApplicationDbContext context)
        {
            if (await context.Categories.AnyAsync())
                return;

            var categories = new List<ItemCategory>
            {
                new ItemCategory
                {
                    Name = "Telefona",
                    Description = "Telefona mobil dhe pajisje elektronike."
                },
                new ItemCategory
                {
                    Name = "Dokumente",
                    Description = "Letërnjoftime, pasaporta dhe dokumente të tjera."
                },
                new ItemCategory
                {
                    Name = "Çelësa",
                    Description = "Çelësa të shtëpisë, veturës dhe objekteve të tjera."
                },
                new ItemCategory
                {
                    Name = "Çanta",
                    Description = "Çanta personale dhe çanta shkolle."
                },
                new ItemCategory
                {
                    Name = "Veshmbathje",
                    Description = "Rroba, këpucë dhe aksesorë."
                },
                new ItemCategory
                {
                    Name = "Të tjera",
                    Description = "Objekte të kategorive të tjera."
                }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }
    }
}
