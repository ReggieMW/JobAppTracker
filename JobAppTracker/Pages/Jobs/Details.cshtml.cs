using JobAppTracker.Data;
using JobAppTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobAppTracker.Pages.Jobs;

public class DetailsModel(IJobRepository repo) : PageModel
{
    public Job Item { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var job = await repo.GetByIdAsync(id);
        if (job is null) return NotFound();
        Item = job;
        return Page();
    }
}