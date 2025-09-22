using System.Data;
using Dapper;
using JobAppTracker.Models;

namespace JobAppTracker.Data;

public class JobRepository(IDbConnection db) : IJobRepository
{
    private const string SelectColumns = @"
        AppID, JobTitle, Company, PostingURL, Status, DateApplied, InterviewAt,
        Notes, ContactName, ContactEmail";

    public async Task<IEnumerable<Job>> GetAllAsync()
    {
        var sql = $"""
            SELECT {SelectColumns}
            FROM jobs
            ORDER BY DateApplied DESC, AppID DESC;
        """;
        return await db.QueryAsync<Job>(sql);
    }

    public async Task<Job?> GetByIdAsync(int appId)
    {
        var sql = $"""
            SELECT {SelectColumns}
            FROM jobs
            WHERE AppID = @AppID;
        """;
        return await db.QuerySingleOrDefaultAsync<Job>(sql, new { AppID = appId });
    }

    public async Task<int> CreateAsync(Job job)
    {
        var sql = """
            INSERT INTO jobs
                (JobTitle, Company, PostingURL, Status, DateApplied, InterviewAt,
                 Notes, ContactName, ContactEmail)
            VALUES
                (@JobTitle, @Company, @PostingURL, @Status, @DateApplied, @InterviewAt,
                 @Notes, @ContactName, @ContactEmail);
            SELECT LAST_INSERT_ID();
        """;

        // Thanks to the registered type handlers, Dapper will:
        // - store Status as string (e.g., "Applied")
        // - store DateApplied as DateTime (from DateOnly)
        return await db.ExecuteScalarAsync<int>(sql, job);
    }

    public async Task<bool> UpdateAsync(Job job)
    {
        var sql = """
            UPDATE jobs
            SET JobTitle=@JobTitle,
                Company=@Company,
                PostingURL=@PostingURL,
                Status=@Status,
                DateApplied=@DateApplied,
                InterviewAt=@InterviewAt,
                Notes=@Notes,
                ContactName=@ContactName,
                ContactEmail=@ContactEmail
            WHERE AppID=@AppID;
        """;
        var rows = await db.ExecuteAsync(sql, job);
        return rows == 1;
    }

    public async Task<bool> DeleteAsync(int appId)
    {
        var sql = "DELETE FROM jobs WHERE AppID=@AppID;";
        var rows = await db.ExecuteAsync(sql, new { AppID = appId });
        return rows == 1;
    }
}
