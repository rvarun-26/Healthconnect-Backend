using Microsoft.EntityFrameworkCore;

namespace PatientDashboardService.Models
{
    public class PatientDashboardDbContext : DbContext
    {
        public PatientDashboardDbContext(DbContextOptions<PatientDashboardDbContext> options)
            : base(options)
        {
        }

        public DbSet<PatientDashboard> PatientAppointments { get; set; }
    }
}
