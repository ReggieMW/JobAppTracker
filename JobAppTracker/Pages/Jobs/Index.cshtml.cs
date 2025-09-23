using JobAppTracker.Data;
using JobAppTracker.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobAppTracker.Pages.Jobs;

public class IndexModel(IJobRepository repo) : PageModel
{
    public IEnumerable<Job> Items { get; private set; } = Array.Empty<Job>();

    public async Task OnGetAsync()
    {
        Items = await repo.GetAllAsync();
    }
}
