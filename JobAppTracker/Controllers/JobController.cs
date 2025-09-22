using Microsoft.AspNetCore.Mvc;
using JobAppTracker.Data;

namespace JobAppTracker.Controllers;

public class JobController : Controller
{
    private readonly IJobRepository _jobRepository;

    public JobController(IJobRepository jobRepository)
    {
        _jobRepository = jobRepository;
    }

    // GET
    public IActionResult Index()
    {
        var jobs = _jobRepository.GetAllAsync();
        return View(jobs);
    }

}