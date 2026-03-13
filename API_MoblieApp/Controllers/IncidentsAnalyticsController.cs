using Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIRS_API.DTO.Dashboard;
using System.Security.Claims;

namespace SIRS_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/incidents")]
    public class IncidentsAnalyticsController : ControllerBase
    {
        private readonly Ai_Reports_Context _context;

        public IncidentsAnalyticsController(Ai_Reports_Context context)
        {
            _context = context;
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyIncidents()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var citizen = await _context.TbCitizen
                .Include(c => c.LstReport)
                    .ThenInclude(r => r.LstHandle)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == userId && !c.IsDeleted);

            if (citizen == null)
                return NotFound(new { message = "Citizen profile not found" });

            var reports = citizen.LstReport
                .Where(r => !r.IsDeleted)
                .ToList();

            var grouped = reports
                .GroupBy(r => new { r.Report_Submit.Year, r.Report_Submit.Month })
                .Select(g =>
                {
                    int resolvedCount = g.Count(r =>
                    {
                        var lastStatus = r.LstHandle
                            .OrderByDescending(h => h.Report_ID)
                            .Select(h => h.Status)
                            .FirstOrDefault();
                        return lastStatus == "Resolved";
                    });

                    var sampleDate = new DateTime(g.Key.Year, g.Key.Month, 1);

                    return new MonthlyIncidentDto
                    {
                        Month = sampleDate.ToString("MMM"),
                        Incidents = g.Count(),
                        Resolved = resolvedCount
                    };
                })
                .OrderBy(x => x.Month)
                .ToList();

            return Ok(grouped);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetIncidentsByCategory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var citizen = await _context.TbCitizen
                .Include(c => c.LstReport)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == userId && !c.IsDeleted);

            if (citizen == null)
                return NotFound(new { message = "Citizen profile not found" });

            var colorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Fire", "#F97373" },
                { "Medical", "#FB923C" },
                { "Crime", "#4ADE80" },
                { "Infrastructure", "#60A5FA" }
            };

            var grouped = citizen.LstReport
                .Where(r => !r.IsDeleted && !string.IsNullOrWhiteSpace(r.Report_Category))
                .GroupBy(r => r.Report_Category!)
                .Select(g =>
                {
                    var name = g.Key;
                    colorMap.TryGetValue(name, out var color);

                    return new CategoryIncidentDto
                    {
                        Name = name,
                        Count = g.Count(),
                        Color = color
                    };
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            return Ok(grouped);
        }
    }
}

