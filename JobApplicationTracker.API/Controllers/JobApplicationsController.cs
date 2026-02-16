using JobApplicationTracker.API.DTOs;
using JobApplicationTracker.API.Models;
using JobApplicationTracker.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobApplicationTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class JobApplicationsController : ControllerBase
    {
        private readonly IJobApplicationService _jobService;

        public JobApplicationsController(IJobApplicationService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var apps = _jobService.GetAll(userId);
            return Ok(apps);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateJobApplicationDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var jobApp = new JobApplication
            {
                Position = dto.Position,
                Company = dto.Company,
                Notes = dto.Notes,
                Status = dto.Status,
                UserId = userId
            };

            var created = _jobService.Create(jobApp);
            return Ok(created);
        }
    }
}
