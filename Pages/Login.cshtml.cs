using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NicoTik.Pages
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginModel(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [BindProperty]
        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Email invalid")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Parola este obligatorie")]
        [DataType(DataType.Password)]
        [Display(Name = "Parolă")]
        public string Parola { get; set; } = string.Empty;

        [BindProperty]
        [Display(Name = "Ține-mă minte")]
        public bool TineMinte { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _signInManager.PasswordSignInAsync(
                Email, Parola, TineMinte, lockoutOnFailure: true);

            if (result.Succeeded)
                return RedirectToPage("/Admin/Index");

            if (result.IsLockedOut)
                ErrorMessage = "Contul este blocat temporar. Încearcă din nou în 10 minute.";
            else
                ErrorMessage = "Email sau parolă incorectă.";

            return Page();
        }
    }
}