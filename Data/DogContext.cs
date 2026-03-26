using Microsoft.EntityFrameworkCore;

namespace _11._3DogAPI.Data
{
    public class DogContext:DbContext
    {
        public DogContext(DbContextOptions<DogContext> options) : base(options)
        {
        }

        public DbSet<Dog> Dogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dog>().HasData
                (
                    new Dog {Id = 1 , Name = "Lucky", Age = 2, Breed = "Chihuahua", Color ="Brown" },
                    new Dog { Id = 2, Name = "Max", Age = 4, Breed = "Labrador", Color = "Black" },
                    new Dog { Id = 3, Name = "Bella", Age = 1, Breed = "Poodle", Color = "White" }
                );
        }
    }
}
