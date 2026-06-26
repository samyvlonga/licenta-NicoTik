using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;
using NicoTik.Services;

namespace NicoTik.Pages
{
    public class ComandaConfirmataModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IEmailService _emailService;

        public ComandaConfirmataModel(ApplicationDbContext db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        public Comanda? Comanda { get; set; }
        public bool PlataReusita { get; set; }

        public async Task<IActionResult> OnGetAsync(string? session_id, int? id)
        {
            
            if (id.HasValue)
            {
                Comanda = await _db.Comenzi
                    .Include(c => c.LiniiComanda).ThenInclude(l => l.Produs)
                    .FirstOrDefaultAsync(c => c.Id == id.Value);

                if (Comanda == null)
                    return RedirectToPage("/Magazine");

                PlataReusita = true;
                return Page();
            }

            
            if (string.IsNullOrEmpty(session_id))
                return RedirectToPage("/Magazine");

            var service = new Stripe.Checkout.SessionService();
            var session = await service.GetAsync(session_id);

            if (session.PaymentStatus != "paid")
            {
                PlataReusita = false;
                return Page();
            }

            
            var comandaExistenta = await _db.Comenzi
                .Include(c => c.LiniiComanda).ThenInclude(l => l.Produs)
                .FirstOrDefaultAsync(c => c.StripeSessionId == session_id);

            if (comandaExistenta != null)
            {
                Comanda = comandaExistenta;
                PlataReusita = true;
                return Page();
            }

   
            var input = HttpContext.Session
                .GetObjectFromJson<CheckoutInputModel>("CheckoutInput");
            var itemsCos = HttpContext.Session
                .GetObjectFromJson<List<CosItem>>("Cos");

            if (input == null || itemsCos == null || !itemsCos.Any())
                return RedirectToPage("/Magazine");

         
            var comanda = new Comanda
            {
                NumeClient = input.NumeClient,
                Telefon = input.Telefon,
                Email = input.Email,
                Adresa = input.Adresa,
                Localitate = input.Localitate,
                Judet = input.Judet,
                CodPostal = input.CodPostal,
                Observatii = input.Observatii,
                Total = itemsCos.Sum(i => i.PretUnitar * i.Cantitate),
                Status = "Noua",
                StatusPlata = "Platita",
                StripeSessionId = session_id,
                DataComanda = DateTime.Now
            };
            _db.Comenzi.Add(comanda);
            await _db.SaveChangesAsync();

            foreach (var item in itemsCos)
            {
                _db.ComenziProduse.Add(new ComandaProdus
                {
                    ComandaId = comanda.Id,
                    ProdusId = item.ProdusId,
                    Cantitate = item.Cantitate,
                    PretUnitar = item.PretUnitar
                });

                var produs = await _db.Produse.FindAsync(item.ProdusId);
                if (produs != null)
                    produs.Stoc -= item.Cantitate;
            }
            await _db.SaveChangesAsync();

            var comandaEmail = await _db.Comenzi
                .Include(c => c.LiniiComanda).ThenInclude(l => l.Produs)
                .FirstAsync(c => c.Id == comanda.Id);
            await _emailService.TrimiteEmailComandaAsync(comandaEmail);

            HttpContext.Session.Remove("Cos");
            HttpContext.Session.Remove("CheckoutInput");

            Comanda = comandaEmail;
            PlataReusita = true;
            return Page();
        }
    }
}