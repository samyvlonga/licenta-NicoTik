using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NicoTik.Models;

namespace NicoTik.Pages
{
    public class CosModel : PageModel
    {
        
        public List<CosItem> ItemsCos { get; set; } = new();

       
        public decimal Total { get; set; }

        
        public void OnGet()
        {
            ItemsCos = HttpContext.Session.GetObjectFromJson<List<CosItem>>("Cos") ?? new List<CosItem>();
            Total = ItemsCos.Sum(i => i.PretUnitar * i.Cantitate);
        }

        
        public IActionResult OnPostUpdateCantitate(int produsId, int cantitate)
        {
            var cos = HttpContext.Session.GetObjectFromJson<List<CosItem>>("Cos") ?? new List<CosItem>();

            var item = cos.FirstOrDefault(i => i.ProdusId == produsId);
            if (item != null)
            {
                if (cantitate <= 0)
                {
                   
                    cos.Remove(item);
                }
                else
                {
                    item.Cantitate = cantitate;
                }
            }

            HttpContext.Session.SetObjectAsJson("Cos", cos);
            return RedirectToPage();
        }

        
        public IActionResult OnPostStergeItem(int produsId)
        {
            var cos = HttpContext.Session.GetObjectFromJson<List<CosItem>>("Cos") ?? new List<CosItem>();
            var item = cos.FirstOrDefault(i => i.ProdusId == produsId);

            if (item != null)
            {
                cos.Remove(item);
                HttpContext.Session.SetObjectAsJson("Cos", cos);
            }

            TempData["Succes"] = "Produsul a fost eliminat din cos.";
            return RedirectToPage();
        }

        
        public IActionResult OnPostGolesteCos()
        {
            HttpContext.Session.Remove("Cos");
            return RedirectToPage();
        }
    }
}
