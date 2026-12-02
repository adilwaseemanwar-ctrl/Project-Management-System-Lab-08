using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Hospital_Management_System.Pages.Admissions;
public class IndexModel : PageModel
{
    private readonly HospitalRepository _r;
    public IndexModel(HospitalRepository r) => _r = r;
    [BindProperty] public DateTime Date { get; set; } = DateTime.Today;
    [BindProperty] public Dictionary<int, string> Statuses { get; set; } = [];
    public List<Patient> Patients { get; set; } = [];
    public List<AdmissionRecord> Records { get; set; } = [];
    public async Task OnGetAsync(DateTime? date)
    {
        Date = date?.Date ?? DateTime.Today;
        Patients = await _r.GetPatientsAsync();
        Records = await _r.GetAdmissionsAsync(Date);
        foreach (var p in Patients)
            Statuses[p.Id] = Records.FirstOrDefault(x => x.PatientId == p.Id)?.Status ?? "Admitted";
    }
    public async Task<IActionResult> OnPostAsync()
    {
        Patients = await _r.GetPatientsAsync();
        foreach (var p in Patients)
        {
            var status = Statuses.GetValueOrDefault(p.Id, "Admitted");
            if (status is "Admitted" or "Discharged")
                await _r.SaveAdmissionAsync(p.Id, Date, status);
        }
        return RedirectToPage(new { date = Date.ToString("yyyy-MM-dd") });
    }
}
