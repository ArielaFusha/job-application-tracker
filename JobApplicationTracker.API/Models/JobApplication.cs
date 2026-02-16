namespace JobApplicationTracker.API.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        public string Position { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
