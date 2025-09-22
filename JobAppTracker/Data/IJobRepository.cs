using JobAppTracker.Models;

namespace JobAppTracker.Data;

public interface IJobRepository
{
        Task<IEnumerable<Job>> GetAllAsync();
        Task<Job?> GetByIdAsync(int appId);
        Task<int> CreateAsync(Job job);
        Task<bool> UpdateAsync(Job job);
        Task<bool> DeleteAsync(int appId);
}