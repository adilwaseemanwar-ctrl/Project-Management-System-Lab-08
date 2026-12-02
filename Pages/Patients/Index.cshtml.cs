using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Hospital_Management_System.Pages.Patients;
public class IndexModel : PageModel
{
    private readonly HospitalRepository _r;
    public List<Patient> Patients { get; set; } = [];
    public IndexModel(HospitalRepository r) => _r = r;
    public async Task OnGetAsync() => Patients = await _r.GetPatientsAsync();
}
