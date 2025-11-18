using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatientDashboardService.Models
{
    public class PatientDashboard
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string PatientName { get; set; }
        public string PatientEmail { get; set; }
        public string DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Mode { get; set; }
        public string Symptoms { get; set; }
        public string Status { get; set; }
        public string? Consultation { get; set; }
    }
}
