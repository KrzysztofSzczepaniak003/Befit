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
    public class SessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var sessions = _context.Session
                .Where(s => s.UserID == userId);

            return View(await sessions.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(s => s.Id == id && s.UserID == userId);

            if (session == null) return NotFound();

            return View(session);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Start,End")] Session session)
        {
            if (ModelState.IsValid)
            {
                session.UserID = User.FindFirstValue(ClaimTypes.NameIdentifier);

                _context.Add(session);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(s => s.Id == id && s.UserID == userId);

            if (session == null) return NotFound();

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Start,End")] Session session)
        {
            if (id != session.Id) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var sessionFromDb = await _context.Session
                .FirstOrDefaultAsync(s => s.Id == id && s.UserID == userId);

            if (sessionFromDb == null) return NotFound();

            if (ModelState.IsValid)
            {
                sessionFromDb.Start = session.Start;
                sessionFromDb.End = session.End;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(s => s.Id == id && s.UserID == userId);

            if (session == null) return NotFound();

            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(s => s.Id == id && s.UserID == userId);

            if (session != null)
            {
                _context.Session.Remove(session);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}