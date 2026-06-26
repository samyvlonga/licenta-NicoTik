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
    public class CereriModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public CereriModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<CerereOferta> Cereri { get; set; } = new();
        public int CereriNezolvate { get; set; }

        public async Task OnGetAsync()
        {
            Cereri = await _db.CereriOferta
                .OrderByDescending(c => c.DataTrimitere)
                .ToListAsync();

            CereriNezolvate = Cereri.Count(c => !c.EsteRezolvat);
        }

        
        public async Task<IActionResult> OnPostToggleRezolvatAsync(int id)
        {
            var cerere = await _db.CereriOferta.FindAsync(id);
            if (cerere != null)
            {
                cerere.EsteRezolvat = !cerere.EsteRezolvat;
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        
        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var cerere = await _db.CereriOferta.FindAsync(id);
            if (cerere != null)
            {
                _db.CereriOferta.Remove(cerere);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
