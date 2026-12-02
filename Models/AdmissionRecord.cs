namespace Hospital_Management_System.Models;
public class AdmissionRecord
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = "";
    public string Disease { get; set; } = "";
    public string Doctor { get; set; } = "";
    public DateTime AdmissionDate { get; set; }
    public string Status { get; set; } = "Admitted";
}
