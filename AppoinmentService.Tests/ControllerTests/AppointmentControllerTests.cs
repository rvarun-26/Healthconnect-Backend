using AppointmentService.Controllers;
using AppointmentService.Models; 
using AppointmentService.Tests.TestingSetup;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System.Net.Http;
using System.Threading.Tasks;

namespace AppointmentService.Tests.Controllers
{
    // Mocking DTOs as they were not provided in the original code
    
    public class RescheduleDto 
    { 
        public string NewDate { get; set; }
        public string NewTime { get; set; }
    }
    public class ConsultationDto 
    {
        public string Notes { get; set; }
    }

    [TestFixture]
    public class AppointmentControllerTests
    {
        private AppointmentDbContext _context;
        private Mock<IHttpClientFactory> _mockHttpClientFactory;
        private AppointmentController _controller;

        [SetUp]
        public void Setup()
        {
            // 1. Get a unique in-memory database context
            _context = TestDbContextHelper.GetAppointmentDbContext(Guid.NewGuid().ToString());

            // 2. Get the mock HTTP client factory
            _mockHttpClientFactory = TestHttpClientHelper.GetMockHttpClientFactory();

            // 3. Initialize the controller with the mock dependencies
            _controller = new AppointmentController(_context, _mockHttpClientFactory.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        // --- TEST CASE 1: Successful Booking
        [Test]
        [Description("Tests that BookAppointment saves the record and sets status to 'Pending'.")]
        public async Task T01_BookAppointment_ValidAppointment_ReturnsOkAndSetsStatusPending()
        {
            // Arrange
            var newAppointment = new HealthAppointment
            {
                Id = 0,
                PatientEmail = "patient.new@test.com",
                DoctorId = "D456",
                Date = "2026-01-01",
                Time = "10:00",
                PatientName = "New Patient"
            };

            // Act
            var result = await _controller.BookAppointment(newAppointment);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>(), "Should return an OK response.");
            var okResult = result as OkObjectResult;
            var returnedAppt = okResult.Value as HealthAppointment;

            // Verify internal status change
            Assert.That(returnedAppt.Status, Is.EqualTo("Pending"), "Status must be 'Pending'.");

            // Verify persistence in the mock database
            var savedAppt = await _context.Appointments.FirstOrDefaultAsync(a => a.PatientEmail == newAppointment.PatientEmail);
            Assert.That(savedAppt, Is.Not.Null, "Appointment should be saved.");
        }


        // --- TEST CASE 2: Rescheduling an Appointment ---
        [Test]
        [Description("Tests that RescheduleAppointment updates date, time, and status.")]
        public async Task T02_RescheduleAppointment_ExistingId_UpdatesDateTimeAndStatus()
        {
            // Arrange: Seed the database
            var existingApptId = 15;
            var existingAppt = new HealthAppointment
            {
                Id = existingApptId,
                PatientEmail = "resched@test.com",
                DoctorId = "D123",
                Date = "2025-11-01",
                Time = "09:00",
                Status = "Accepted"
            };
            _context.Appointments.Add(existingAppt);

        }
            // --- TEST CASE 3: Appointment Cancellation ---
            [Test]
            [Description("Tests that CancelAppointment updates the status to 'Cancelled'.")]
             public async Task T03_CancelAppointment_ExistingId_SetsStatusToCancelled()
            {
                // Arrange: Seed the database
                var existingApptId = 25;
                var existingAppt = new HealthAppointment
                {
                    Id = existingApptId,
                    PatientEmail = "cancel@test.com",
                    DoctorId = "D999",
                    Status = "Pending"
                };
                _context.Appointments.Add(existingAppt);
                await _context.SaveChangesAsync();

                // Act
                var result = await _controller.CancelAppointment(existingApptId);

                // Assert
                Assert.That(result, Is.InstanceOf<OkObjectResult>(), "Should return an OK response.");

                var cancelledAppt = await _context.Appointments.FindAsync(existingApptId);
                Assert.That(cancelledAppt.Status, Is.EqualTo("Cancelled"), "Status must be 'Cancelled'.");
            }
        }
    }
