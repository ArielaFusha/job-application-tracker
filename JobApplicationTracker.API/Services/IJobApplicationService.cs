using JobApplicationTracker.API.Models;

namespace JobApplicationTracker.API.Services
{
    public interface IJobApplicationService
    {
        IEnumerable<JobApplication> GetAll(int userId);
        JobApplication Create(JobApplication jobApp);
    }
}
