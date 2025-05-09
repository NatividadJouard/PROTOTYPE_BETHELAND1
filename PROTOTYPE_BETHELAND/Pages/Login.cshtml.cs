using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PROTOTYPE_BETHELAND.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnPost()
        {
            // Dummy check: replace with your real auth logic
            if (Username == "admin" && Password == "password")
            {
                // Set session (requires services.AddSession in Startup.cs)
                HttpContext.Session.SetString("UserSession", Username);

                // Redirect to dashboard (Index.cshtml)
                return RedirectToPage("/Index");
            }
            else
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }
        }
    }

}
