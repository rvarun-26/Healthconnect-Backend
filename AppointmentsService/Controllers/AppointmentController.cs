using AppointmentService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace AppointmentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public AppointmentController(AppointmentDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        
        [Authorize(Roles = "Patient")]
        [HttpPost("book")]
        public async Task<IActionResult> BookAppointment([FromBody] HealthAppointment appointment)
        {

            appointment.Status = "Pending";
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            await ForwardToPatientDashboard(appointment);
            await ForwardToDoctorDashboard(appointment);

            return Ok(appointment);
        }

        [HttpPut("reschedule/{id}")]
        public async Task<IActionResult> RescheduleAppointment(int id, [FromBody] RescheduleDto dto)
        {
            var appt = await _context.Appointments.FindAsync(id);
            appt.Date = dto.NewDate;
            appt.Time = dto.NewTime;
            appt.Status = "Rescheduled";
            await _context.SaveChangesAsync();

            await ForwardToPatientDashboard(appt);
            await ForwardToDoctorDashboard(appt);

            return Ok(appt);
        }

      

        [HttpPut("cancel/{id}")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var appt = await _context.Appointments.FindAsync(id);
            appt.Status = "Cancelled";
            await _context.SaveChangesAsync();

            await ForwardToPatientDashboard(appt);
            await ForwardToDoctorDashboard(appt);

            return Ok(appt);
        }

        [HttpPut("consult/{id}")]
        public async Task<IActionResult> AddConsultation(int id, [FromBody] ConsultationDto dto)
        {
            var appt = await _context.Appointments.FindAsync(id);
            appt.Consultation = dto.Notes;
            appt.Status = "Completed";
            await _context.SaveChangesAsync();

            await ForwardToPatientDashboard(appt);
            await ForwardToDoctorDashboard(appt);

            return Ok(appt);
        }

        [Authorize(Roles = "Patient")]
        [HttpPut("accept/{id}")]
        public async Task<IActionResult> AcceptRescheduledAppointment(int id)
        {
            var appt = await _context.Appointments.FindAsync(id);
            if (appt == null)
                return NotFound("Appointment not found.");

            appt.Status = "Accepted";
            await _context.SaveChangesAsync();

            await ForwardToPatientDashboard(appt);
            await ForwardToDoctorDashboard(appt);

            return Ok(appt);
        }

        //Get appointments by patient email
        //[Authorize(Roles = "patient")]
        [HttpGet("by-patient")]
        public async Task<IActionResult> GetAppointmentsByPatient([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required.");

            var appointments = await _context.Appointments
                .Where(a => a.PatientEmail.ToLower() == email.ToLower())
                .ToListAsync();

            return Ok(appointments);
        }
        //inter service communication methods
        private async Task ForwardToPatientDashboard(HealthAppointment appt)
        {
            var client = _httpClientFactory.CreateClient();
            var payload = new
            {
                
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

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            await client.PostAsync("http://localhost:5151/api/PatientDashboard/sync", content);
        }

        private async Task ForwardToDoctorDashboard(HealthAppointment appt)
        {
            var client = _httpClientFactory.CreateClient();
            var payload = new
            {
                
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

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            await client.PostAsync("http://localhost:5127/api/DoctorDashboard/sync", content);
        }
    }
}



