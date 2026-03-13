using Database;
using Database.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIRS_API.DTO.Dashboard;
using System.Security.Claims;

namespace SIRS_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly Ai_Reports_Context _context;

        public DashboardController(Ai_Reports_Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns high level statistics for the dashboard summary cards.
        /// </summary>
        /// <remarks>
        /// The statistics are calculated for the currently authenticated citizen.
        /// </remarks>
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var citizen = await _context.TbCitizen
                .Include(c => c.LstReport)
                .ThenInclude(r => r.LstHandle)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == userId && !c.IsDeleted);

            if (citizen == null)
                return NotFound(new { message = "Citizen profile not found." });

            var reports = citizen.LstReport;

            var statusList = reports.Select(r =>
            {
                var lastHandle = r.LstHandle.LastOrDefault();
                return lastHandle?.Status;
            }).ToList();

            int totalReports = reports.Count;
            int pending = statusList.Count(s => s == null || s == "Pending");
            int inProgress = statusList.Count(s => s == "In Progress");
            int resolved = statusList.Count(s => s == "Resolved");

            // Simple placeholder trend values; can be refined later.
            var stats = new List<DashboardStatDto>
            {
                new DashboardStatDto
                {
                    Label = "Total Reports",
                    Value = totalReports,
                    Trend = 5.2,
                    TrendClass = "text-emerald-500"
                },
                new DashboardStatDto
                {
                    Label = "Pending",
                    Value = pending,
                    Trend = 1.5,
                    TrendClass = "text-emerald-500"
                },
                new DashboardStatDto
                {
                    Label = "In Progress",
                    Value = inProgress,
                    Trend = -2.1,
                    TrendClass = "text-red-500"
                },
                new DashboardStatDto
                {
                    Label = "Resolved",
                    Value = resolved,
                    Trend = 8.0,
                    TrendClass = "text-emerald-500"
                }
            };

            return Ok(stats);
        }
    }
}

