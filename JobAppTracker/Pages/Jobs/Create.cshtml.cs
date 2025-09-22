using JobAppTracker.Data;
using JobAppTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobAppTracker.Pages.Jobs;

public class CreateModel(IJobRepository repo) : PageModel
{
    [BindProperty] public Job Item { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await repo.CreateAsync(Item);
        return RedirectToPage("Index");
    }
}