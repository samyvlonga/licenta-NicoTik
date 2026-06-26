using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;

namespace NicoTik.Pages
{
    public class LucrariRealizateModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public LucrariRealizateModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<LucrareRealizata> Lucrari { get; set; } = new();
        public List<string> Categorii { get; set; } = new();

        public async Task OnGetAsync()
        {
            Lucrari = await _db.LucrariRealizate
                .Where(l => l.Activ)
                .OrderByDescending(l => l.AnRealizare)
                .ThenByDescending(l => l.DataAdaugare)
                .ToListAsync();

        
            Categorii = Lucrari
                .Select(l => l.Categorie)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }
    }
}
