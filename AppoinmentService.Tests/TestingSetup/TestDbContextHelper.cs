// Path: AppointmentService.Tests/Dependencies/TestDbContextHelper.cs

using AppointmentService.Models;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.Protected;
using System.Net;

namespace AppointmentService.Tests.TestingSetup
{
    public static class TestDbContextHelper
    {
        // Replace 'AppointmentDbContext' with the actual context class name from your Models
        public static AppointmentDbContext GetAppointmentDbContext(string databaseName)
        {
            var options = new DbContextOptionsBuilder<AppointmentDbContext>()
                .UseInMemoryDatabase(databaseName: databaseName)
                .Options;

            var context = new AppointmentDbContext(options);

            // Ensures a clean slate for each test run
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            return context;
        }
    }
}