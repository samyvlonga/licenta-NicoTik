using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NicoTik.Models
{
    
    public class Produs
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele produsului este obligatoriu")]
        [StringLength(200)]
        [Display(Name = "Nume produs")]
        public string Nume { get; set; } = string.Empty;
        [Required(ErrorMessage = "Descrierea este obligatorie")]
        [Display(Name = "Descriere")]
        public string Descriere { get; set; } = string.Empty;
        [Required(ErrorMessage = "Categoria este obligatorie")]
        [Display(Name = "Categorie")]
        public string Categorie { get; set; } = string.Empty;
        [Display(Name = "Brand / Producator")]
        public string? Brand { get; set; }
        [Required]
        [Display(Name = "Pret (lei)")]
        [Range(0.01, 999999, ErrorMessage = "Pretul trebuie sa fie pozitiv")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Pret { get; set; }

        [Required]
        [Display(Name = "Unitate de masura")]
        public string UnitateMasura { get; set; } = "sac";

        [Display(Name = "Stoc disponibil")]
        [Range(0, 999999)]
        public int Stoc { get; set; } = 0;

        [Display(Name = "Imagine produs")]
        public string? ImagePath { get; set; }

        [Display(Name = "Produs recomandat")]
        public bool Recomandat { get; set; } = false;

        [Display(Name = "Activ")]
        public bool Activ { get; set; } = true;

        public DateTime DataAdaugare { get; set; } = DateTime.Now;
        
        public ICollection<ComandaProdus> LiniiComanda { get; set; } = new List<ComandaProdus>();
    }

    
    public class Comanda
    {
        public int Id { get; set; }

        // ---- Date client ----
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


        public string? StripeSessionId { get; set; }

        public string StatusPlata { get; set; } = "Neplatita";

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

        [Display(Name = "Observatii")]
        [StringLength(1000)]
        public string? Observatii { get; set; }

        
        
        [Display(Name = "Status")]
        public string Status { get; set; } = "Noua";

        [Display(Name = "Total (lei)")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Display(Name = "Nota admin")]
        public string? NotaAdmin { get; set; }

        public DateTime DataComanda { get; set; } = DateTime.Now;

        
        public ICollection<ComandaProdus> LiniiComanda { get; set; } = new List<ComandaProdus>();
    }

    
    public class ComandaProdus
    {
        public int Id { get; set; }

        public int ComandaId { get; set; }
        public Comanda Comanda { get; set; } = null!;

        
        public int ProdusId { get; set; }
        public Produs Produs { get; set; } = null!;

        
        [Display(Name = "Cantitate")]
        [Range(1, 9999)]
        public int Cantitate { get; set; } = 1;


        [Display(Name = "Pret unitar (lei)")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PretUnitar { get; set; }

        [NotMapped]
        public decimal TotalLinie => Cantitate * PretUnitar;
    }
}
