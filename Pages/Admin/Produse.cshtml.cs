using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;

namespace NicoTik.Pages.Admin
{
    [Authorize] 
    public class ProduseModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        public ProduseModel(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

     
        public List<Produs> Produse { get; set; } = new();

        
        public async Task OnGetAsync()
        {
            Produse = await _db.Produse
                .OrderBy(p => p.Categorie)
                .ThenBy(p => p.Nume)
                .ToListAsync();
        }

        
        public async Task<IActionResult> OnPostAdaugaProdusAsync(
    string Nume, string Categorie, string? Brand,
    string Descriere, decimal Pret, string UnitateMasura,
    int Stoc, IFormFile? Imagine, bool Recomandat = false)
        {
            if (string.IsNullOrWhiteSpace(Nume) || string.IsNullOrWhiteSpace(Descriere))
            {
                TempData["Eroare"] = "Completati toate campurile obligatorii.";
                return RedirectToPage();
            }

            var produs = new Produs
            {
                Nume = Nume.Trim(),
                Categorie = Categorie,
                Brand = Brand?.Trim(),
                Descriere = Descriere.Trim(),
                Pret = Pret,
                UnitateMasura = UnitateMasura.Trim(),
                Stoc = Stoc,
                Recomandat = Recomandat,
                Activ = true,
                DataAdaugare = DateTime.Now
            };

        
            if (Imagine != null && Imagine.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "images", "produse");
                Directory.CreateDirectory(uploadsDir);

                var extensiiPermise = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(Imagine.FileName).ToLowerInvariant();

                if (extensiiPermise.Contains(ext))
                {
                    var numeFisier = $"produs_{Guid.NewGuid()}{ext}";
                    var cale = Path.Combine(uploadsDir, numeFisier);
                    using var stream = new FileStream(cale, FileMode.Create);
                    await Imagine.CopyToAsync(stream);
                    produs.ImagePath = $"/images/produse/{numeFisier}";
                }
            }

            _db.Produse.Add(produs);
            await _db.SaveChangesAsync();

            TempData["Succes"] = $"Produsul '{produs.Nume}' a fost adaugat cu succes.";
            return RedirectToPage();
        }

        
        public async Task<IActionResult> OnPostEditeazaProdusAsync(
    int Id, string Nume, string Categorie, string? Brand,
    decimal Pret, string UnitateMasura, int Stoc,
    IFormFile? Imagine, bool Recomandat = false)
        {
            var produs = await _db.Produse.FindAsync(Id);
            if (produs == null)
            {
                TempData["Eroare"] = "Produsul nu a fost gasit.";
                return RedirectToPage();
            }

            produs.Nume = Nume.Trim();
            produs.Categorie = Categorie;
            produs.Brand = Brand?.Trim();
            produs.Pret = Pret;
            produs.UnitateMasura = UnitateMasura.Trim();
            produs.Stoc = Stoc;
            produs.Recomandat = Recomandat;

            
            if (Imagine != null && Imagine.Length > 0)
            {
                var extensiiPermise = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(Imagine.FileName).ToLowerInvariant();

                if (extensiiPermise.Contains(ext))
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "produse");
                    Directory.CreateDirectory(uploadsDir);

                    
                    if (!string.IsNullOrEmpty(produs.ImagePath))
                    {
                        var caleVeche = Path.Combine(_env.WebRootPath, produs.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(caleVeche))
                            System.IO.File.Delete(caleVeche);
                    }

                    
                    var numeFisier = $"produs_{Guid.NewGuid()}{ext}";
                    var cale = Path.Combine(uploadsDir, numeFisier);
                    using var stream = new FileStream(cale, FileMode.Create);
                    await Imagine.CopyToAsync(stream);
                    produs.ImagePath = $"/images/produse/{numeFisier}";
                }
            }

            await _db.SaveChangesAsync();

            TempData["Succes"] = $"Produsul '{produs.Nume}' a fost actualizat.";
            return RedirectToPage();
        }

        
        public async Task<IActionResult> OnPostToggleActivAsync(int id)
        {
            var produs = await _db.Produse.FindAsync(id);
            if (produs == null)
            {
                TempData["Eroare"] = "Produsul nu a fost gasit.";
                return RedirectToPage();
            }

            produs.Activ = !produs.Activ;
            await _db.SaveChangesAsync();

            var stareNoua = produs.Activ ? "activ" : "inactiv";
            TempData["Succes"] = $"Produsul '{produs.Nume}' este acum {stareNoua}.";
            return RedirectToPage();
        }
    }
}
