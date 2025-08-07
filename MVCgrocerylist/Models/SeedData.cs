using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MVCgrocerylist.Data;  
using MVCgrocerylist.Models;
using System;
using System.Linq;

namespace MVCgrocerylist.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new MVCgrocerylistContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<MVCgrocerylistContext>>()))
            {
                // Look for any groceries.
                if (context.grocery.Any())
                {
                    return;   // DB has been seeded
                }

                context.grocery.AddRange(
                     new grocery
                     {
                         Name = "Rice",
                         buyingDate = DateTime.Parse("2025-07-10"),
                         Note = "5kg bag",
                         Price = 350.00M,
                         Status = GroceryStatus.Purchased
                     },
                    new grocery
                    {
                        Name = "Sugar",
                        buyingDate = DateTime.Parse("2025-07-12"),
                        Note = "Refined sugar - 2kg",
                        Price = 180.00M,
                        Status = GroceryStatus.Pending
                    },
                    new grocery
                    {
                        Name = "Chicken",
                        buyingDate = DateTime.Parse("2025-07-13"),
                        Note = "Frozen, 1.5kg",
                        Price = 420.00M,
                        Status = GroceryStatus.Cancelled
                    },
                    new grocery
                    {
                        Name = "Cooking Oil",
                        buyingDate = DateTime.Parse("2025-07-15"),
                        Note = "Soybean - 1L",
                        Price = 160.00M,
                        Status = GroceryStatus.Expired
                    }
                                );

                context.SaveChanges();
            }
        }
    }
}
