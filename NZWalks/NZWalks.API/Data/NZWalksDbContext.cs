using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions)
        {
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }

        public DbSet<Image> Images { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var difficulties = new List<Difficulty>
            {
                new Difficulty{Id = Guid.Parse("0768d95a-b2b1-411b-89c4-087b97ba7ef2"), Name="Easy"},
                new Difficulty{Id = Guid.Parse("3068fd0f-f9f6-4ff9-9590-4e3460280c00"), Name="Medium"},
                new Difficulty{Id = Guid.Parse("e2ecd5bb-64b1-466e-b5a5-bb7575f10b82"), Name="Hard"},
            };
            //Seed difficulties to database
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            var regions = new List<Region>
            {
                new Region{Id= Guid.Parse("ffa04ecd-6e87-46ed-a97d-553dec96e8bc"), Code="ACK", Name="AckLand", RegionImageUrl="ack.jpg"},
                new Region{Id= Guid.Parse("9bb9a25b-ee10-463a-a98d-8b40f587bdab"), Code="WSH", Name="WashigTon", RegionImageUrl="washing.png"},
                new Region{Id= Guid.Parse("ed494979-9a2e-47ac-a260-125ed5850a45"), Code="PMM", Name="Modi", RegionImageUrl="modi.png"},
                new Region{Id= Guid.Parse("9db2118b-c3e5-4634-a1a6-d37bc779260b"), Code="CH", Name="Chinnaswamy", RegionImageUrl="chin.png"},
            };

            modelBuilder.Entity<Region>().HasData(regions);

        }
    }
}
