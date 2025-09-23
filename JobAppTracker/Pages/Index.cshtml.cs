using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobAppTracker.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGet()
        => RedirectToPage("/Jobs/Index");
}