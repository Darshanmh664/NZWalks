using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NZWalks.API.Data
{
    public class NZWalksAuthDbContext : IdentityDbContext
    {
        public NZWalksAuthDbContext(DbContextOptions<NZWalksAuthDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var rederRoleId = "ab78ca49-c7ba-478e-9b0a-acc573011521";
            var writerRoleId = "bcdbde1c-2401-4221-985f-e93aff0cf9b5";
            var roles = new List<IdentityRole>
            {
                new IdentityRole{Id=rederRoleId,ConcurrencyStamp =rederRoleId , Name="Reader", NormalizedName="Reader".ToUpper()},
                new IdentityRole{Id=writerRoleId,ConcurrencyStamp =writerRoleId , Name="Writer", NormalizedName="Writer".ToUpper()},
            };

            builder.Entity<IdentityRole>().HasData(roles);
        }

        
    }
}
