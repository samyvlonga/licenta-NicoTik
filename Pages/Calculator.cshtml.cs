using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using System.Text.Json;

namespace NicoTik.Pages
{
    public class CalculatorModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public CalculatorModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<string> ServiciiDisponibile { get; set; } = new();
        public string PreturiJson { get; set; } = "[]";

        public async Task OnGetAsync()
        {
            var preturi = await _db.ServiciiPreturi
                .Where(s => s.Activ)
                .OrderBy(s => s.Nume)
                .ThenBy(s => s.Calitate)
                .ToListAsync();

            ServiciiDisponibile = preturi
                .Select(p => p.Nume)
                .Distinct()
                .ToList();

         
            var preturiJs = preturi.Select(p => new
            {
                nume = p.Nume,
                calitate = p.Calitate,
                pretMin = p.PretMinLeiPeMP,
                pretMax = p.PretMaxLeiPeMP,
                descriere = p.DescriereInclus
            });

            PreturiJson = JsonSerializer.Serialize(preturiJs);
        }
    }
}