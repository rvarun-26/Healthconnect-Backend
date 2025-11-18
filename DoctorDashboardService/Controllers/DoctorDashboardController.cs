using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoctorDashboardService.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace DoctorDashboardService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorDashboardController : ControllerBase
    {
        private readonly DoctorDashboardDbContext _context;

        public DoctorDashboardController(DoctorDashboardDbContext context)
        {
            _context = context;
        }

        

        [AllowAnonymous]
        [HttpPost("sync")]
        public async Task<IActionResult> SyncAppointment([FromBody] DoctorDashboard appt)
        {
            DoctorDashboard existing = null;

            //  Try matching by ID first
            if (appt.Id > 0)
            {
                existing = await _context.DoctorAppointments.FindAsync(appt.Id);
            }

            // Fallback to composite key if ID not found
            if (existing == null)
            {
                existing = await _context.DoctorAppointments.FirstOrDefaultAsync(a =>
                    a.DoctorId == appt.DoctorId &&
                    a.PatientEmail == appt.PatientEmail &&
                a.Date == appt.Date &&
                a.Time == appt.Time &&
                a.Status != "Completed" &&
        a.Status != "Cancelled");


            }

            if (existing != null)
            {
                //  Update existing record
                existing.DoctorId = appt.DoctorId;
                existing.Status = appt.Status;
                existing.Consultation = appt.Consultation;
                existing.Date = appt.Date;
                existing.Time = appt.Time;
                existing.Mode = appt.Mode;
                existing.Symptoms = appt.Symptoms;
                existing.PatientName = appt.PatientName;
                existing.DoctorName = appt.DoctorName;
                existing.Specialization = appt.Specialization;
            }
            else
            {
                //  Defensive insert: ignore incoming ID to avoid conflict
                appt.Id = 0;
                _context.DoctorAppointments.Add(appt);
            }

            await _context.SaveChangesAsync();
            Console.WriteLine($"📥 Doctor sync: {appt.PatientEmail} — {appt.Date} {appt.Time} — Status: {appt.Status}");
            return Ok(appt);
        }


        [Authorize(Roles = "Doctor")]
        [HttpGet("appointments")]
        public async Task<IActionResult> GetDoctorAppointments([FromQuery] string doctorId)
        {
            if (string.IsNullOrWhiteSpace(doctorId))
                return BadRequest("Doctor ID is required.");

            var appointments = await _context.DoctorAppointments
                .Where(a => a.DoctorId == doctorId)
                .ToListAsync();

            return Ok(appointments);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("consult/{id}")]
        public async Task<IActionResult> AddConsultationNotes(int id, [FromBody] ConsultationDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Notes))
                return BadRequest("Consultation notes are required.");

            var appt = await _context.DoctorAppointments.FindAsync(id);
            if (appt == null)
                return NotFound($"Appointment with ID {id} not found.");

            appt.Consultation = dto.Notes;
            appt.Status = "Completed";

            await _context.SaveChangesAsync();
            await SyncToPatientDashboard(appt);

            return Ok(appt);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("cancel/{id}")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var appt = await _context.DoctorAppointments.FindAsync(id);
            if (appt == null)
                return NotFound($"Appointment with ID {id} not found.");

            appt.Status = "Cancelled";
            await _context.SaveChangesAsync();
            await SyncToPatientDashboard(appt);

            return Ok(appt);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("reschedule/{id}")]
        public async Task<IActionResult> RescheduleAppointment(int id, [FromBody] RescheduleDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Date) || string.IsNullOrWhiteSpace(dto.Time))
                return BadRequest("New date and time are required.");

            var appt = await _context.DoctorAppointments.FindAsync(id);
            if (appt == null)
                return NotFound($"Appointment with ID {id} not found.");

            appt.Date = dto.Date;
            appt.Time = dto.Time;
            appt.Status = "Rescheduled";

            await _context.SaveChangesAsync();
            await SyncToPatientDashboard(appt);

            return Ok(appt);
        }

        private async Task SyncToPatientDashboard(DoctorDashboard appt)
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

                var response = await client.PostAsJsonAsync("http://localhost:5151/api/PatientDashboard/sync", payload);
                response.EnsureSuccessStatusCode();

                Console.WriteLine($"✅ Synced to PatientDashboard: {appt.PatientEmail} on {appt.Date} at {appt.Time} — Status: {appt.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Sync to PatientDashboard failed: {ex.Message}");
            }
        }
    }
}



