using JobApplicationTracker.API.Models;

namespace JobApplicationTracker.API.DTOs
{
    public class CreateJobApplicationDto
    {
        public string Position { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public ApplicationStatus Status { get; set; }
    }
}
