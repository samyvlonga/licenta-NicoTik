using System.ComponentModel.DataAnnotations;

namespace NicoTik.Models
{
    //formular client
    public class CerereOferta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele este obligatoriu")]
        [StringLength(100, ErrorMessage = "Maxim 100 caractere")]
        [Display(Name = "Nume și prenume")]
        public string Nume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefonul este obligatoriu")]
        [Phone(ErrorMessage = "Număr de telefon invalid")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Adresă email invalidă")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vă rugăm selectați un serviciu")]
        [Display(Name = "Tip serviciu")]
        public string TipServiciu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Localitatea este obligatorie")]
        [Display(Name = "Localitate")]
        public string Localitate { get; set; } = string.Empty;

        [Display(Name = "Suprafață aproximativă (mp)")]
        [Range(1, 99999, ErrorMessage = "Suprafață invalidă")]
        public int? Suprafata { get; set; }

        [Display(Name = "Descrierea proiectului")]
        [StringLength(2000, ErrorMessage = "Maxim 2000 caractere")]
        public string? Descriere { get; set; }

        
        public DateTime DataTrimitere { get; set; } = DateTime.Now;
        public bool EsteRezolvat { get; set; } = false;
        public string? NotaAdmin { get; set; }
    }


    
    public class LucrareRealizata
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        [Display(Name = "Titlu proiect")]
        public string Titlu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        [Display(Name = "Descriere")]
        public string Descriere { get; set; } = string.Empty;

        [Required(ErrorMessage = "Locația este obligatorie")]
        [Display(Name = "Locație")]
        public string Locatie { get; set; } = string.Empty;

        [Required(ErrorMessage = "Categoria este obligatorie")]
        [Display(Name = "Categorie")]
        public string Categorie { get; set; } = string.Empty;
        

        [Display(Name = "An realizare")]
        public int AnRealizare { get; set; } = DateTime.Now.Year;

        [Display(Name = "Suprafață (mp)")]
        public int? Suprafata { get; set; }

        
        [Display(Name = "Cale imagine")]
        public string? ImagePath { get; set; }

        [Display(Name = "Afișat pe homepage")]
        public bool AfisatPeHomepage { get; set; } = false;

        [Display(Name = "Activ")]
        public bool Activ { get; set; } = true;

        public DateTime DataAdaugare { get; set; } = DateTime.Now;
    }


    
    public class Testimonial
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nume client")]
        public string NumeClient { get; set; } = string.Empty;

        [Display(Name = "Localitate client")]
        public string? LocalitateClient { get; set; }

        [Required]
        [Display(Name = "Recenzie")]
        public string TextRecenzie { get; set; } = string.Empty;

        [Range(1, 5)]
        [Display(Name = "Rating (1-5 stele)")]
        public int Rating { get; set; } = 5;

        [Display(Name = "Activ")]
        public bool Activ { get; set; } = true;

        public DateTime DataAdaugare { get; set; } = DateTime.Now;
    }


    
    public class Serviciu
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Titlu serviciu")]
        public string Titlu { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Descriere scurtă")]
        public string DescriereScurta { get; set; } = string.Empty;

        [Display(Name = "Descriere detaliată")]
        public string? DescriereDetaliata { get; set; }

        [Display(Name = "Iconiță Bootstrap (ex: bi-house)")]
        public string Iconita { get; set; } = "bi-house";

        [Display(Name = "Ordine afișare")]
        public int Ordine { get; set; } = 0;

        [Display(Name = "Activ")]
        public bool Activ { get; set; } = true;
    }
    
    public class ServiciuPret
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nume serviciu")]
        public string Nume { get; set; } = string.Empty;

        [Display(Name = "Calitate")]
        public string Calitate { get; set; } = string.Empty;
        

        [Display(Name = "Preț minim (lei/mp)")]
        public decimal PretMinLeiPeMP { get; set; }

        [Display(Name = "Preț maxim (lei/mp)")]
        public decimal PretMaxLeiPeMP { get; set; }

        [Display(Name = "Descriere materiale incluse")]
        public string? DescriereInclus { get; set; }

        [Display(Name = "Activ")]
        public bool Activ { get; set; } = true;
    }
    public class LucrareBeforeAfter
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Titlu lucrare")]
        public string Titlu { get; set; } = string.Empty;

        [Display(Name = "Locație")]
        public string Locatie { get; set; } = string.Empty;

        [Display(Name = "Categorie")]
        public string Categorie { get; set; } = string.Empty;

        [Display(Name = "Descriere")]
        public string? Descriere { get; set; }

        [Display(Name = "Imagine ÎNAINTE")]
        public string? ImageBefore { get; set; }

        [Display(Name = "Imagine DUPĂ")]
        public string? ImageAfter { get; set; }

        [Display(Name = "Activ")]
        public bool Activ { get; set; } = true;

        public DateTime DataAdaugare { get; set; } = DateTime.Now;
    }
}
