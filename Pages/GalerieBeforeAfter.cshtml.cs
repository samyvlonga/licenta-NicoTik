using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;

namespace NicoTik.Pages
{
    public class GalerieBeforeAfterModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public GalerieBeforeAfterModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<LucrareBeforeAfter> Lucrari { get; set; } = new();

        public async Task OnGetAsync()
        {
            Lucrari = await _db.LucrariBeforeAfter
                .Where(l => l.Activ)
                .OrderByDescending(l => l.DataAdaugare)
                .ToListAsync();
        }
    }
}