using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureNotePlatform.Constants;
using SecureNotePlatform.Data;
using SecureNotePlatform.Models;

namespace SecureNotePlatform.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalNotes = await _context.Notes.CountAsync();
            var logs = await _context.NoteAccessLogs.ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalNotes = totalNotes,
                TotalAccessAttempts = logs.Count,
                SuccessfulAccesses = logs.Count(l => l.IsSuccess),
                FailedAccesses = logs.Count(l => !l.IsSuccess),

                TopViewedNotes = logs
                    .GroupBy(l => l.NoteId)
                    .Select(g => new NoteStat
                    {
                        NoteId = g.Key,
                        AccessCount = g.Count()
                    })
                    .OrderByDescending(x => x.AccessCount)
                    .Take(5)
                    .ToList()
            };

            return View(viewModel);
        }
    }
}