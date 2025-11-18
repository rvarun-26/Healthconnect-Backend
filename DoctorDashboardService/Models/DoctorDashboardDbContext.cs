using Microsoft.EntityFrameworkCore;

namespace DoctorDashboardService.Models
{
    public class DoctorDashboardDbContext : DbContext
    {
        public DoctorDashboardDbContext(DbContextOptions<DoctorDashboardDbContext> options)
            : base(options) { }

        public DbSet<DoctorDashboard> DoctorAppointments { get; set; }
    }
}
