using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureNotePlatform.Data;
using SecureNotePlatform.Models;
using SecureNotePlatform.Services;
using System.Security.Cryptography;
using System.Text;

namespace SecureNotePlatform.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEncryptionService _encryptionService;
        private readonly UserManager<IdentityUser> _userManager;

        public NotesController(ApplicationDbContext context, IEncryptionService encryptionService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _encryptionService = encryptionService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var expiredNotes = await _context.Notes
                .Where(n => n.ExpirationDate.HasValue && n.ExpirationDate < DateTime.UtcNow)
                .ToListAsync();

            if (expiredNotes.Any())
            {
                _context.Notes.RemoveRange(expiredNotes);
                await _context.SaveChangesAsync();
            }

            var notes = await _context.Notes
                .Where(n => n.OwnerId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notes);
        }

        [AllowAnonymous]
        public IActionResult Find()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public IActionResult Find(int noteId)
        {
            return RedirectToAction("ViewNote", new { id = noteId });
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string content, string notePassword, string expiryOption)
        {
            if (string.IsNullOrWhiteSpace(content) || string.IsNullOrWhiteSpace(notePassword))
            {
                ModelState.AddModelError("", "Content and Password are required.");
                return View();
            }

            var userId = _userManager.GetUserId(User);
            var (encryptedText, iv) = _encryptionService.Encrypt(content, notePassword);

            DateTime? expirationDate = expiryOption switch
            {
                "1hour" => DateTime.UtcNow.AddHours(1),
                "1day" => DateTime.UtcNow.AddDays(1),
                "1week" => DateTime.UtcNow.AddDays(7),
                _ => null
            };

            var note = new Note
            {
                OwnerId = userId,
                EncryptedContent = encryptedText,
                InitializationVector = iv,
                PasswordHash = HashNotePassword(notePassword),
                CreatedAt = DateTime.UtcNow,
                ExpirationDate = expirationDate,
                DeleteAfterRead = (expiryOption == "read")
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public async Task<IActionResult> ViewNote(int? id)
        {
            if (id == null) return NotFound();

            var note = await _context.Notes.FirstOrDefaultAsync(m => m.Id == id);

            if (note == null) return NotFound();

            if (note.ExpirationDate.HasValue && note.ExpirationDate < DateTime.UtcNow)
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
                return NotFound("This note has expired and been deleted.");
            }

            return View(note);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewNote(int id, string password)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            if (note.ExpirationDate.HasValue && note.ExpirationDate < DateTime.UtcNow)
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
                ViewBag.Error = "This note has expired.";
                return View();
            }

            var inputHash = HashNotePassword(password);

            if (note.PasswordHash != inputHash)
            {
                ViewBag.Error = "Incorrect password.";
                return View(note);
            }

            try
            {
                var plainText = _encryptionService.Decrypt(note.EncryptedContent, password, note.InitializationVector);
                ViewBag.DecryptedContent = plainText;

                if (note.DeleteAfterRead)
                {
                    _context.Notes.Remove(note);
                }

                await _context.SaveChangesAsync();
            }
            catch
            {
                ViewBag.Error = "Decryption failed. The key might be incorrect.";
            }

            return View(note);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (note.OwnerId != userId) return Forbid();

            if (note.DeleteAfterRead)
            {
                return BadRequest("Self-destructing notes cannot be edited.");
            }

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string password)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            var inputHash = HashNotePassword(password);

            if (note.PasswordHash != inputHash)
            {
                ViewBag.Error = "Wrong password! Cannot decrypt for editing.";
                return View(note);
            }

            try
            {
                var plainText = _encryptionService.Decrypt(note.EncryptedContent, password, note.InitializationVector);
                ViewBag.DecryptedContent = plainText;
                ViewBag.EditMode = true;
                ViewBag.CurrentPassword = password;
            }
            catch
            {
                ViewBag.Error = "Decryption failed.";
            }

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, string content, string password)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (note.OwnerId != userId) return Forbid();

            var (encryptedText, iv) = _encryptionService.Encrypt(content, password);

            note.EncryptedContent = encryptedText;
            note.InitializationVector = iv;
            note.PasswordHash = HashNotePassword(password);

            _context.Update(note);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (note.OwnerId != userId) return Forbid();

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private string HashNotePassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}