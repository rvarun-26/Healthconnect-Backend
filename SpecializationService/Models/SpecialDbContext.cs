using Microsoft.EntityFrameworkCore;

namespace SpecializationService.Models
{
    public class SpecialDbContext : DbContext
    {
        public SpecialDbContext(DbContextOptions<SpecialDbContext> options) : base(options)

        {

        }

      
        public DbSet<Specialization> specialization { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Specialization>().HasData(
                new Specialization
                {
                    Id = 1,
                    Name = "Cardiology",
                    ImageUrl = "https://tse2.mm.bing.net/th/id/OIP.ilm146UswuRHW8K4lm049AHaEK?w=272&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3"
                },
                new Specialization
                {
                    Id = 2,
                    Name = "Dermatology",
                    ImageUrl = "https://tse2.mm.bing.net/th/id/OIP.sMy86_p-Z55WXrpLA7b-_AHaE8?w=302&h=201&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3"
                },
                new Specialization
                {
                    Id = 3,
                    Name = "Orthopedics",
                    ImageUrl = "https://tse4.mm.bing.net/th/id/OIP.wSRR9jauAt5d_zeQbML5aAHaDH?w=208&h=140&c=6&r=0&o=7&dpr=1.5&pid=1.7&rm=3"
                },
                new Specialization
                {
                    Id = 4,
                    Name = "Pediatrics",
                    ImageUrl = "https://tse3.mm.bing.net/th/id/OIP.lY2bPuvD7BMzjptSktaZeAHaG1?w=188&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3"
                },
                new Specialization
                {
                    Id = 5,
                    Name = "Neurology",
                    ImageUrl = "https://tse1.mm.bing.net/th/id/OIP.rATubpZLtA7rrlwtxshpvgHaFj?w=181&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3"
                },
                new Specialization
                {
                    Id = 6,
                    Name = "Dentist",
                    ImageUrl = "https://tse4.mm.bing.net/th/id/OIP.Q_jRyCyNBOKCpwdasXKsFQHaEK?w=280&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3"
                }
            );
        }
    }
}
