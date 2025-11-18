using Microsoft.EntityFrameworkCore;

namespace AppointmentService.Models
{
    public class AppointmentDbContext : DbContext
    {
        public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
            : base(options) { }

        public DbSet<HealthAppointment> Appointments { get; set; }
    }
}
