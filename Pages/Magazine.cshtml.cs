using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NicoTik.Data;
using NicoTik.Models;

namespace NicoTik.Pages
{
    public class MagazineModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public MagazineModel(ApplicationDbContext db)
        {
            _db = db;
        }

        
        public List<Produs> Produse { get; set; } = new();


        public List<Produs> ProduseRecomandate { get; set; } = new();


        public List<string> Categorii { get; set; } = new();

        [BindProperty(SupportsGet = true, Name = "categorie")]
        public string? CategorieSelectata { get; set; }

        
        public int NrProduseCos { get; set; }

      
        public decimal TotalCos { get; set; }

        
        public async Task OnGetAsync()
        {
            
            var query = _db.Produse.Where(p => p.Activ);

            
            if (!string.IsNullOrEmpty(CategorieSelectata))
            {
                query = query.Where(p => p.Categorie == CategorieSelectata);
            }

           
            Produse = await query
                .OrderByDescending(p => p.Stoc > 0)
                .ThenBy(p => p.Categorie)
                .ThenBy(p => p.Nume)
                .ToListAsync();

            
            if (string.IsNullOrEmpty(CategorieSelectata))
            {
                ProduseRecomandate = Produse.Where(p => p.Recomandat).ToList();
            }

            
            Categorii = await _db.Produse
                .Where(p => p.Activ)
                .Select(p => p.Categorie)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            
            var cos = HttpContext.Session.GetObjectFromJson<List<CosItem>>("Cos") ?? new List<CosItem>();
            NrProduseCos = cos.Sum(i => i.Cantitate);
            TotalCos = cos.Sum(i => i.PretUnitar * i.Cantitate);
        }

        
        public async Task<IActionResult> OnPostAdaugaInCosAsync(int produsId, int cantitate = 1)
        {
            
            var produs = await _db.Produse.FindAsync(produsId);
            if (produs == null || !produs.Activ || produs.Stoc == 0)
            {
                TempData["Eroare"] = "Produsul nu este disponibil.";
                return RedirectToPage();
            }

            
            var cos = HttpContext.Session.GetObjectFromJson<List<CosItem>>("Cos") ?? new List<CosItem>();

            
            var itemExistent = cos.FirstOrDefault(i => i.ProdusId == produsId);
            if (itemExistent != null)
            {
                
                itemExistent.Cantitate = Math.Min(itemExistent.Cantitate + cantitate, produs.Stoc);
            }
            else
            {
                
                cos.Add(new CosItem
                {
                    ProdusId = produs.Id,
                    NumeProdus = produs.Nume,
                    UnitateMasura = produs.UnitateMasura,
                    PretUnitar = produs.Pret,
                    Cantitate = Math.Min(cantitate, produs.Stoc)
                });
            }

            HttpContext.Session.SetObjectAsJson("Cos", cos);

            TempData["Succes"] = $"'{produs.Nume}' a fost adaugat in cos!";
            return RedirectToPage(new { categorie = CategorieSelectata });
        }
    
    
    public string GetIconCategorie(string categorie)
    {
        if (categorie == "Tencuieli")         return "bi-brush";
        if (categorie == "Termoizolatie")     return "bi-layers";
        if (categorie == "Placaje")           return "bi-grid-3x3";
        if (categorie == "Vopsele")           return "bi-paint-bucket";
        if (categorie == "Glafuri")            return "bi-border-outer";
        if (categorie == "Accesorii")         return "bi-tools";
        return "bi-box-seam";
    }
}
}
