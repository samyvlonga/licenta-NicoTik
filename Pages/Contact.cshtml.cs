using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NicoTik.Services;

namespace NicoTik.Pages
{
    public class ContactModel : PageModel
    {
        private readonly IEmailService _emailService;

        public ContactModel(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Numele este obligatoriu")]
        [Display(Name = "Nume")]
        public string Nume { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Email invalid")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Subiectul este obligatoriu")]
        [Display(Name = "Subiect")]
        public string Subiect { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Mesajul este obligatoriu")]
        [StringLength(3000)]
        [Display(Name = "Mesaj")]
        public string Mesaj { get; set; } = string.Empty;

        public bool TrimisSuccess { get; set; } = false;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _emailService.TrimiteEmailContactAsync(Nume, Email, Mesaj);

            TrimisSuccess = true;
            ModelState.Clear();
            Nume = Email = Subiect = Mesaj = string.Empty;

            return Page();
        }
    }
}
