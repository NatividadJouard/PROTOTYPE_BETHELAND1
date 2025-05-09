using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PROTOTYPE_BETHELAND.Pages
{
    public class Hire_New_PersonnelModel : PageModel
    {
        [BindProperty]
        public string GeneratedEmployeeId { get; set; }

        public void OnGet()
        {
            // Auto-generate Employee ID
            GeneratedEmployeeId = GenerateEmployeeId();
        }

        public IActionResult OnPost()
        {
            // Handle form submission here (save to DB)
            // Example: retrieve the posted data using Request.Form["fieldName"]

            return RedirectToPage("PersonnelList"); // Redirect after saving
        }

        private string GenerateEmployeeId()
        {
            // Here you'd query your database for the last Employee ID and increment.
            // This is a simple random example:
            Random rnd = new Random();
            int randomNumber = rnd.Next(1000, 9999);
            return $"EMP-{randomNumber}";
        }
    }
}
