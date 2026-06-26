using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Services;
using NicoTik.Models;
using System.ComponentModel.DataAnnotations;

namespace NicoTik.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IEmailService _emailService;

        public CheckoutModel(ApplicationDbContext db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        [BindProperty]
        public CheckoutInputModel Input { get; set; } = new();

        public List<CosItem> ItemsCos { get; set; } = new();

        
        public decimal Total { get; set; }

        
        public IActionResult OnGet()
        {
            ItemsCos = HttpContext.Session.GetObjectFromJson<List<CosItem>>("Cos") ?? new List<CosItem>();

            
            if (!ItemsCos.Any())
                return RedirectToPage("/Magazine");

            Total = ItemsCos.Sum(i => i.PretUnitar * i.Cantitate);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string plata)
        {
            ItemsCos = HttpContext.Session.GetObjectFromJson<List<CosItem>>("Cos")
                ?? new List<CosItem>();

            if (!ItemsCos.Any())
                return RedirectToPage("/Magazine");

            Total = ItemsCos.Sum(i => i.PretUnitar * i.Cantitate);

            if (!ModelState.IsValid)
                return Page();

           
            foreach (var item in ItemsCos)
            {
                var produs = await _db.Produse.FindAsync(item.ProdusId);
                if (produs == null || produs.Stoc < item.Cantitate)
                {
                    ModelState.AddModelError("",
                        $"Produsul '{item.NumeProdus}' nu mai are stoc suficient.");
                    return Page();
                }
            }

            
            if (plata == "transfer")
            {
                HttpContext.Session.SetObjectAsJson("CheckoutInput", Input);

                var lineItems = ItemsCos.Select(item =>
                    new Stripe.Checkout.SessionLineItemOptions
                    {
                        PriceData = new Stripe.Checkout.SessionLineItemPriceDataOptions
                        {
                            Currency = "ron",
                            UnitAmount = (long)(item.PretUnitar * 100),
                            ProductData = new Stripe.Checkout.SessionLineItemPriceDataProductDataOptions
                            {
                                Name = item.NumeProdus
                            }
                        },
                        Quantity = item.Cantitate
                    }).ToList();

                var domeniu = $"{Request.Scheme}://{Request.Host}";

                var options = new Stripe.Checkout.SessionCreateOptions
                {
                    Mode = "payment",
                    LineItems = lineItems,
                    CustomerEmail = Input.Email,
                    SuccessUrl = domeniu + "/ComandaConfirmata?session_id={CHECKOUT_SESSION_ID}",
                    CancelUrl = domeniu + "/Checkout"
                };

                var service = new Stripe.Checkout.SessionService();
                var session = await service.CreateAsync(options);

                Response.Headers["Location"] = session.Url;
                return new StatusCodeResult(303);
            }

            
            var comanda = new Comanda
            {
                NumeClient = Input.NumeClient,
                Telefon = Input.Telefon,
                Email = Input.Email,
                Adresa = Input.Adresa,
                Localitate = Input.Localitate,
                Judet = Input.Judet,
                CodPostal = Input.CodPostal,
                Observatii = Input.Observatii,
                Total = Total,
                Status = "Noua",
                StatusPlata = "Ramburs la livrare",
                DataComanda = DateTime.Now
            };

            _db.Comenzi.Add(comanda);
            await _db.SaveChangesAsync();

            
            foreach (var item in ItemsCos)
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

            
            return RedirectToPage("/ComandaConfirmata", new { id = comanda.Id });
        }
    }

    
    public class CheckoutInputModel
    {
        [Required(ErrorMessage = "Numele este obligatoriu")]
        [StringLength(100)]
        [Display(Name = "Nume si prenume")]
        public string NumeClient { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefonul este obligatoriu")]
        [Phone(ErrorMessage = "Numar de telefon invalid")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Adresa email invalida")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adresa este obligatorie")]
        [Display(Name = "Adresa livrare")]
        public string Adresa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Localitatea este obligatorie")]
        [Display(Name = "Localitate")]
        public string Localitate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Judetul este obligatoriu")]
        [Display(Name = "Judet")]
        public string Judet { get; set; } = string.Empty;

        [Display(Name = "Cod postal")]
        public string? CodPostal { get; set; }

        [StringLength(1000)]
        [Display(Name = "Observatii")]
        public string? Observatii { get; set; }
    }
}
