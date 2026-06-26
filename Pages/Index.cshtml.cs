using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;

namespace NicoTik.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public IndexModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Serviciu> Servicii { get; set; } = new();
        public List<LucrareRealizata> LucrariRecente { get; set; } = new();
        public List<Testimonial> Testimoniale { get; set; } = new();

        public async Task OnGetAsync()
        {
            
            Servicii = await _db.Servicii
                .Where(s => s.Activ)
                .OrderBy(s => s.Ordine)
                .ToListAsync();

            
            LucrariRecente = await _db.LucrariRealizate
                .Where(l => l.Activ && l.AfisatPeHomepage)
                .OrderByDescending(l => l.AnRealizare)
                .Take(3)
                .ToListAsync();

            
            Testimoniale = await _db.Testimoniale
                .Where(t => t.Activ)
                .Take(3)
                .ToListAsync();
        }
    }
}
