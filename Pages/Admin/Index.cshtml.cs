using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;
using Microsoft.AspNetCore.Authorization;

namespace NicoTik.Pages.Admin
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public IndexModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public int TotalCereri { get; set; }
        public int CereriNezolvate { get; set; }
        public int TotalLucrari { get; set; }
        public int TotalTestimoniale { get; set; }
        public List<CerereOferta> CereriRecente { get; set; } = new();

        public async Task OnGetAsync()
        {
            TotalCereri = await _db.CereriOferta.CountAsync();
            CereriNezolvate = await _db.CereriOferta.CountAsync(c => !c.EsteRezolvat);
            TotalLucrari = await _db.LucrariRealizate.CountAsync(l => l.Activ);
            TotalTestimoniale = await _db.Testimoniale.CountAsync(t => t.Activ);

            CereriRecente = await _db.CereriOferta
                .OrderByDescending(c => c.DataTrimitere)
                .Take(10)
                .ToListAsync();
        }
    }
}
