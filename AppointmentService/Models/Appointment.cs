public class Appointment
{
    public int Id { get; set; } // Unique appointment ID
    public string DoctorId { get; set; } // Matches frontend doctorId param
    public string DoctorName { get; set; }
    public string Specialization { get; set; }
    public string PatientName { get; set; }
    public string PatientEmail { get; set; }
    public string Date { get; set; } // Store as string or DateTime
    public string Time { get; set; } // e.g. "10:30 AM"
    public string Mode { get; set; } // "Online" or "Offline"
    public string Symptoms { get; set; }
    public string Status { get; set; } // "Pending", "Confirmed", etc.
}
