namespace JobAppTracker.Models;

public class Job
{
    public enum AppStatus
    {
        Applied, 
        Interview,
        Offer,
        Rejected,
        Withdrawn
    }
    
    public int AppID { get; set; }
    public string JobTitle { get; set; }
    public string Company { get; set; }
    public string PostingURL { get; set; }


    public AppStatus Status { get; set; } = AppStatus.Applied;
    public DateOnly DateApplied { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateTime? InterviewAt { get; set; }

    public string Notes { get; set; }   = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
}