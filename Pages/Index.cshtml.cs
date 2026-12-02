using Hospital_Management_System.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Hospital_Management_System.Pages;
public class IndexModel : PageModel
{
    private readonly HospitalRepository _repo;
    public int Patients { get; set; }
    public int Admitted { get; set; }
    public int Discharged { get; set; }
    public IndexModel(HospitalRepository r) => _repo = r;
    public async Task OnGetAsync()
    {
        Patients = await _repo.PatientCountAsync();
        var counts = await _repo.CountAdmissionsAsync(DateTime.Today);
        Admitted = counts.admitted;
        Discharged = counts.discharged;
    }
}
