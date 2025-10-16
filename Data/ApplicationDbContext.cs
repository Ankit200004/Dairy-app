using DairyApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DairyApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
               
        }

        public DbSet<DairyEntry> DairyEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DairyEntry>().HasData(
                new DairyEntry { Id = 1, Title = "Went Hiking", Content = "Went hiking with friends in the hills. It was tiring but fun!", Created = DateTime.Now },
                new DairyEntry { Id = 2, Title = "Study Session", Content = "Studied for 3 hours today — focused on JavaScript and React.", Created = DateTime.Now },
                new DairyEntry { Id = 3, Title = "Family Dinner", Content = "Had dinner with family. Mom made paneer masala and it was delicious!", Created = DateTime.Now },
                new DairyEntry { Id = 4, Title = "Watched a Movie", Content = "Watched 'Interstellar' again. The ending still blows my mind.", Created = DateTime.Now },
                new DairyEntry { Id = 5, Title = "Gym Day", Content = "Did upper body workout today. Feeling sore but good.", Created = DateTime.Now },
                new DairyEntry { Id = 6, Title = "Rainy Evening", Content = "It rained heavily today. Enjoyed tea and pakoras while listening to music.", Created = DateTime.Now },
                new DairyEntry { Id = 7, Title = "Coding Practice", Content = "Built a small CRUD app using ASP.NET Core and EF. Learned a lot!", Created = DateTime.Now }
            );

        }
    }
}
