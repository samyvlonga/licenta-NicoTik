using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;
using Microsoft.AspNetCore.Authorization;

namespace NicoTik.Pages.Admin
{
    [Authorize]
    public class BeforeAfterAdminModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public BeforeAfterAdminModel(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public List<LucrareBeforeAfter> Lucrari { get; set; } = new();

        [BindProperty]
        public LucrareBeforeAfter NovaLucrare { get; set; } = new();

        public async Task OnGetAsync()
        {
            Lucrari = await _db.LucrariBeforeAfter
                .OrderByDescending(l => l.DataAdaugare)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAdaugaAsync(
            IFormFile? imageBefore, IFormFile? imageAfter)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "images", "beforeafter");
            Directory.CreateDirectory(uploadsDir);

            var extensiiPermise = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (imageBefore != null && imageBefore.Length > 0)
            {
                var ext = Path.GetExtension(imageBefore.FileName).ToLowerInvariant();
                if (extensiiPermise.Contains(ext))
                {
                    var numeFisier = $"before_{Guid.NewGuid()}{ext}";
                    var cale = Path.Combine(uploadsDir, numeFisier);
                    using var stream = new FileStream(cale, FileMode.Create);
                    await imageBefore.CopyToAsync(stream);
                    NovaLucrare.ImageBefore = $"/images/beforeafter/{numeFisier}";
                }
            }

            if (imageAfter != null && imageAfter.Length > 0)
            {
                var ext = Path.GetExtension(imageAfter.FileName).ToLowerInvariant();
                if (extensiiPermise.Contains(ext))
                {
                    var numeFisier = $"after_{Guid.NewGuid()}{ext}";
                    var cale = Path.Combine(uploadsDir, numeFisier);
                    using var stream = new FileStream(cale, FileMode.Create);
                    await imageAfter.CopyToAsync(stream);
                    NovaLucrare.ImageAfter = $"/images/beforeafter/{numeFisier}";
                }
            }

            NovaLucrare.DataAdaugare = DateTime.Now;
            NovaLucrare.Activ = true;

            _db.LucrariBeforeAfter.Add(NovaLucrare);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Lucrarea \"{NovaLucrare.Titlu}\" a fost adăugată!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActivAsync(int id)
        {
            var lucrare = await _db.LucrariBeforeAfter.FindAsync(id);
            if (lucrare != null)
            {
                lucrare.Activ = !lucrare.Activ;
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var lucrare = await _db.LucrariBeforeAfter.FindAsync(id);
            if (lucrare != null)
            {
                // Șterge imaginile de pe disc
                foreach (var cale in new[] { lucrare.ImageBefore, lucrare.ImageAfter })
                {
                    if (!string.IsNullOrEmpty(cale))
                    {
                        var caleFizica = Path.Combine(_env.WebRootPath, cale.TrimStart('/'));
                        if (System.IO.File.Exists(caleFizica))
                            System.IO.File.Delete(caleFizica);
                    }
                }
                _db.LucrariBeforeAfter.Remove(lucrare);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}