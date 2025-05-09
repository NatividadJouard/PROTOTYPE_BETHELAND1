using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PROTOTYPE_BETHELAND.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToPage("/Login");
            }
            return Page();
        }
    }
}
