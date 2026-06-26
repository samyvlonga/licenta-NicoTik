using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;
using Microsoft.AspNetCore.Authorization;

namespace NicoTik.Pages.Admin
{
    [Authorize]
    public class LucrariModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public LucrariModel(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public List<LucrareRealizata> Lucrari { get; set; } = new();

        [BindProperty]
        public LucrareRealizata NovaLucrare { get; set; } = new();

        public async Task OnGetAsync()
        {
            Lucrari = await _db.LucrariRealizate
                .OrderByDescending(l => l.DataAdaugare)
                .ToListAsync();
        }

       
        public async Task<IActionResult> OnPostAdaugaAsync(IFormFile? imagine)
        {
          
            if (string.IsNullOrEmpty(NovaLucrare.Titlu) ||
                string.IsNullOrEmpty(NovaLucrare.Locatie) ||
                string.IsNullOrEmpty(NovaLucrare.Categorie))
            {
                TempData["Error"] = "Completați câmpurile obligatorii: titlu, locație, categorie.";
                return RedirectToPage();
            }

          
            if (imagine != null && imagine.Length > 0)
            {
              
                var extensiiPermise = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(imagine.FileName).ToLowerInvariant();

                if (extensiiPermise.Contains(ext) && imagine.Length <= 5 * 1024 * 1024)
                {
                   
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "lucrari");
                    Directory.CreateDirectory(uploadsDir);

                    
                    var numeFisier = $"{Guid.NewGuid()}{ext}";
                    var caleFisier = Path.Combine(uploadsDir, numeFisier);

                    using var stream = new FileStream(caleFisier, FileMode.Create);
                    await imagine.CopyToAsync(stream);

                    NovaLucrare.ImagePath = $"/images/lucrari/{numeFisier}";
                }
            }

            NovaLucrare.DataAdaugare = DateTime.Now;
            NovaLucrare.Activ = true;

            _db.LucrariRealizate.Add(NovaLucrare);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Lucrarea \"{NovaLucrare.Titlu}\" a fost adăugată cu succes!";
            return RedirectToPage();
        }

      
        public async Task<IActionResult> OnPostToggleActivAsync(int id)
        {
            var lucrare = await _db.LucrariRealizate.FindAsync(id);
            if (lucrare != null)
            {
                lucrare.Activ = !lucrare.Activ;
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        
        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var lucrare = await _db.LucrariRealizate.FindAsync(id);
            if (lucrare != null)
            {
                
                if (!string.IsNullOrEmpty(lucrare.ImagePath))
                {
                    var caleFizica = Path.Combine(_env.WebRootPath, lucrare.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(caleFizica))
                        System.IO.File.Delete(caleFizica);
                }

                _db.LucrariRealizate.Remove(lucrare);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
