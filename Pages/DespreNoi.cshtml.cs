using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;

namespace NicoTik.Pages
{
    public class DespreNoiModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public DespreNoiModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Testimonial> Testimoniale { get; set; } = new();

        public async Task OnGetAsync()
        {
            Testimoniale = await _db.Testimoniale
                .Where(t => t.Activ)
                .Take(3)
                .ToListAsync();
        }
    }
}
