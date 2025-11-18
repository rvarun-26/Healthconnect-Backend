using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Models
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        public DbSet<User> Register { get; set; }
      //  public object Patients { get; internal set; }
       // public object Doctors { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Register");
        }
    }
}
