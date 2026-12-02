using System.ComponentModel.DataAnnotations;
namespace Hospital_Management_System.Models;
public class Patient
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(10)] public string Gender { get; set; } = "";
    [Range(0, 120)] public int Age { get; set; }
    [StringLength(20)] public string Phone { get; set; } = "";
    [StringLength(150)] public string Disease { get; set; } = "";
    [StringLength(100)] public string Doctor { get; set; } = "";
}
