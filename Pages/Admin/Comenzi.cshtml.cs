using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;

namespace NicoTik.Pages.Admin
{
    [Authorize]
    public class ComenziModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public ComenziModel(ApplicationDbContext db)
        {
            _db = db;
        }

        
        public List<Comanda> Comenzi { get; set; } = new();

        
        public async Task OnGetAsync()
        {
            Comenzi = await _db.Comenzi
                .Include(c => c.LiniiComanda)
                    .ThenInclude(lc => lc.Produs)
                .OrderByDescending(c => c.DataComanda)
                .ToListAsync();
        }

        
        public async Task<IActionResult> OnPostSchimbaStatusAsync(int id, string status)
        {
            var comanda = await _db.Comenzi.FindAsync(id);
            if (comanda == null)
            {
                TempData["Eroare"] = "Comanda nu a fost gasita.";
                return RedirectToPage();
            }

            comanda.Status = status;
            await _db.SaveChangesAsync();

            TempData["Succes"] = $"Comanda #{id} a fost marcata ca '{status}'.";
            return RedirectToPage();
        }

        
        public async Task<IActionResult> OnPostSalveazaNotaAsync(int id, string? nota)
        {
            var comanda = await _db.Comenzi.FindAsync(id);
            if (comanda == null)
            {
                TempData["Eroare"] = "Comanda nu a fost gasita.";
                return RedirectToPage();
            }

            comanda.NotaAdmin = nota;
            await _db.SaveChangesAsync();

            TempData["Succes"] = $"Nota pentru comanda #{id} a fost salvata.";
            return RedirectToPage();
        }
    }
}
