using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.Exercise
                .Include(e => e.Session)
                .Include(e => e.ExerciseType)
                .Where(e => e.Session != null
                    && e.Session.UserID == userId
                    && e.Session.Start >= fourWeeksAgo)
                .GroupBy(e => e.ExerciseType!.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseName = g.Key,
                    TimesPerformed = g.Count(),
                    TotalRepetitions = g.Sum(e => e.NumOfSeries * e.NumOfReps),
                    AverageWeight = g.Average(e => e.Weight),
                    MaxWeight = g.Max(e => e.Weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}