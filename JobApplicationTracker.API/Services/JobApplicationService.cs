using JobApplicationTracker.API.Data;
using JobApplicationTracker.API.Models;
using System.Linq;

namespace JobApplicationTracker.API.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly ApplicationDbContext _context;

        public JobApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<JobApplication> GetAll(int userId)
        {
            return _context.JobApplications
                           .Where(j => j.UserId == userId)
                           .ToList();
        }

        public JobApplication Create(JobApplication jobApp)
        {
            _context.JobApplications.Add(jobApp);
            _context.SaveChanges();
            return jobApp;
        }
    }
}
