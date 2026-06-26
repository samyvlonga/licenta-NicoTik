using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NicoTik.Data;
using NicoTik.Models;
using NicoTik.Services;

namespace NicoTik.Pages
{
    public class CereOfertaModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IEmailService _emailService;

        public CereOfertaModel(ApplicationDbContext db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        [BindProperty]
        public CerereOferta Cerere { get; set; } = new();

        public bool TrimisSuccess { get; set; } = false;

        public void OnGet()
        {
            
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            
            Cerere.DataTrimitere = DateTime.Now;

            
            _db.CereriOferta.Add(Cerere);
            await _db.SaveChangesAsync();

            
            var detalii = $"Serviciu: {Cerere.TipServiciu}<br>" +
                          $"Localitate: {Cerere.Localitate}<br>" +
                          $"Suprafață: {Cerere.Suprafata?.ToString() ?? "nespecificată"} mp<br>" +
                          $"Descriere: {Cerere.Descriere ?? "-"}";

            await _emailService.TrimiteEmailOfertaAsync(
                Cerere.Nume,
                Cerere.Email,
                Cerere.Telefon,
                detalii
            );

            
            TrimisSuccess = true;

            
            ModelState.Clear();
            Cerere = new CerereOferta();

            return Page();
        }
    }
}
