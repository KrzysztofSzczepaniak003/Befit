using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    [Authorize]
    public class ExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercises = _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .Where(e => e.Session != null && e.Session.UserID == userId);

            return View(await exercises.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session != null && e.Session.UserID == userId);

            if (exercise == null) return NotFound();

            return View(exercise);
        }

        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name");

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserID == userId),
                "Id",
                "Start"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Weight,NumOfSeries,NumOfReps,ExerciseTypeId,SessionId")] Exercise exercise)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var sessionBelongsToUser = await _context.Session
                .AnyAsync(s => s.Id == exercise.SessionId && s.UserID == userId);

            if (!sessionBelongsToUser) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name", exercise.ExerciseTypeId);

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserID == userId),
                "Id",
                "Start",
                exercise.SessionId
            );

            return View(exercise);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session != null && e.Session.UserID == userId);

            if (exercise == null) return NotFound();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name", exercise.ExerciseTypeId);

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserID == userId),
                "Id",
                "Start",
                exercise.SessionId
            );

            return View(exercise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Weight,NumOfSeries,NumOfReps,ExerciseTypeId,SessionId")] Exercise exercise)
        {
            if (id != exercise.Id) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exerciseFromDb = await _context.Exercise
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session != null && e.Session.UserID == userId);

            if (exerciseFromDb == null) return NotFound();

            var sessionBelongsToUser = await _context.Session
                .AnyAsync(s => s.Id == exercise.SessionId && s.UserID == userId);

            if (!sessionBelongsToUser) return NotFound();

            if (ModelState.IsValid)
            {
                exerciseFromDb.Weight = exercise.Weight;
                exerciseFromDb.NumOfSeries = exercise.NumOfSeries;
                exerciseFromDb.NumOfReps = exercise.NumOfReps;
                exerciseFromDb.ExerciseTypeId = exercise.ExerciseTypeId;
                exerciseFromDb.SessionId = exercise.SessionId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name", exercise.ExerciseTypeId);

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserID == userId),
                "Id",
                "Start",
                exercise.SessionId
            );

            return View(exercise);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session != null && e.Session.UserID == userId);

            if (exercise == null) return NotFound();

            return View(exercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session != null && e.Session.UserID == userId);

            if (exercise != null)
            {
                _context.Exercise.Remove(exercise);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}