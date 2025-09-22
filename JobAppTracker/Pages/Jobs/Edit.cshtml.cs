using JobAppTracker.Data;
using JobAppTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobAppTracker.Pages.Jobs;

public class EditModel(IJobRepository repo) : PageModel
{
    [BindProperty] public Job Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var job = await repo.GetByIdAsync(id);
        if (job is null) return NotFound();
        Item = job;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var ok = await repo.UpdateAsync(Item);
        if (!ok) return NotFound();
        return RedirectToPage("Index");
    }
}