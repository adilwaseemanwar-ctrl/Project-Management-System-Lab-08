using Hospital_Management_System.Data;
using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Hospital_Management_System.Pages.Patients;
public class CreateModel : PageModel
{
    private readonly HospitalRepository _r;
    public CreateModel(HospitalRepository r) => _r = r;
    [BindProperty] public Patient Patient { get; set; } = new();
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await _r.AddPatientAsync(Patient);
        return RedirectToPage("Index");
    }
}
