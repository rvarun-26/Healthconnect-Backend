
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientDashboardService.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace PatientDashboardService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientDashboardController : ControllerBase
    {
        private readonly PatientDashboardDbContext _context;

        public PatientDashboardController(PatientDashboardDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpPost("sync")]
        public async Task<IActionResult> SyncAppointment([FromBody] PatientDashboard appt)
        {
            Console.WriteLine($"Syncing appointment for: {appt.PatientEmail}, Status: {appt.Status}, Consultation: {appt.Consultation}");

            var existing = await _context.PatientAppointments.FindAsync(appt.Id);
          

            if (existing != null)
            {
                existing.DoctorId = appt.DoctorId;
                existing.Status = appt.Status;
                existing.Consultation = appt.Consultation;
                existing.Date = appt.Date;
                existing.Time = appt.Time;
                existing.Mode = appt.Mode;
                existing.Symptoms = appt.Symptoms;
                existing.DoctorName = appt.DoctorName;
                existing.Specialization = appt.Specialization;
            }
            else
            {
                _context.PatientAppointments.Add(appt);
            }

            await _context.SaveChangesAsync();
            return Ok(appt);
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("appointments")]
        public async Task<IActionResult> GetPatientAppointments([FromQuery] string patientEmail)
        {
            Console.WriteLine($"Fetching appointments for: {patientEmail}");

            if (string.IsNullOrWhiteSpace(patientEmail))
                return BadRequest("Patient email is required.");

            var appointments = await _context.PatientAppointments
                .Where(a => a.PatientEmail.ToLower() == patientEmail.ToLower())
                .ToListAsync();

            return Ok(appointments);
        }

        [Authorize(Roles = "Patient")]
        [HttpPut("reschedule/{id}")]
        public async Task<IActionResult> RescheduleAppointment(int id, [FromBody] RescheduleDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Date) || string.IsNullOrWhiteSpace(dto.Time))
                return BadRequest("New date and time are required.");

            var appt = await _context.PatientAppointments.FindAsync(id);
            if (appt == null)
                return NotFound($"Appointment with ID {id} not found.");

            appt.Date = dto.Date;
            appt.Time = dto.Time;
            //appt.Status = "Rescheduled";
            appt.Status = "PatientRescheduled";

            await _context.SaveChangesAsync();
            await ForwardToAppointmentService(appt);
            await ForwardToDoctorDashboard(appt); // ✅ NEW: sync to doctor dashboard

            return Ok(appt);
        }

        [Authorize(Roles = "Patient")]
        [HttpPut("accept/{id}")]
        public async Task<IActionResult> AcceptAppointment(int id)
        {
            var appt = await _context.PatientAppointments.FindAsync(id);
            if (appt == null)
                return NotFound($"Appointment with ID {id} not found.");

            appt.Status = "Accepted";

            await _context.SaveChangesAsync();
            await ForwardToAppointmentService(appt);
            await ForwardToDoctorDashboard(appt); // ✅ NEW: sync to doctor dashboard

            return Ok(appt);
        }

        private async Task ForwardToAppointmentService(PatientDashboard appt)
        {
            try
            {
                var client = new HttpClient();

                var payload = new
                {
                    //appt.Id,
                    appt.PatientName,
                    appt.PatientEmail,
                    appt.DoctorId,
                    appt.DoctorName,
                    appt.Specialization,
                    appt.Date,
                    appt.Time,
                    appt.Mode,
                    appt.Symptoms,
                    appt.Status,
                    appt.Consultation
                };

                var response = await client.PostAsJsonAsync("http://localhost:5258/api/appointment/sync", payload);
                response.EnsureSuccessStatusCode();

                Console.WriteLine($"✅ Synced to AppointmentService: {appt.PatientEmail} — {appt.Date} {appt.Time} — Status: {appt.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Sync to AppointmentService failed: {ex.Message}");
            }
        }

        private async Task ForwardToDoctorDashboard(PatientDashboard appt)
        {
            try
            {
                var client = new HttpClient();

                var payload = new
                {
                    //appt.Id,
                    appt.DoctorId,
                    appt.DoctorName,
                    appt.Specialization,
                    appt.PatientName,
                    appt.PatientEmail,
                    appt.Date,
                    appt.Time,
                    appt.Mode,
                    appt.Symptoms,
                    appt.Status,
                    appt.Consultation
                };

                var response = await client.PostAsJsonAsync("http://localhost:5127/api/DoctorDashboard/sync", payload);
                response.EnsureSuccessStatusCode();

                Console.WriteLine($"✅ Synced to DoctorDashboard: {appt.PatientEmail} — {appt.Date} {appt.Time} — Status: {appt.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Sync to DoctorDashboard failed: {ex.Message}");
            }
        }
    }
}


