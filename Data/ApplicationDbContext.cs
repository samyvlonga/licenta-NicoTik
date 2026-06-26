using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NicoTik.Models;

namespace NicoTik.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CerereOferta> CereriOferta { get; set; }
        public DbSet<LucrareRealizata> LucrariRealizate { get; set; }
        public DbSet<Testimonial> Testimoniale { get; set; }
        public DbSet<Serviciu> Servicii { get; set; }
        public DbSet<ServiciuPret> ServiciiPreturi { get; set; }
        public DbSet<LucrareBeforeAfter> LucrariBeforeAfter { get; set; }

        
        public DbSet<Produs> Produse { get; set; }
        public DbSet<Comanda> Comenzi { get; set; }
        public DbSet<ComandaProdus> ComenziProduse { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            

            modelBuilder.Entity<Serviciu>().HasData(
                new Serviciu { Id = 1, Titlu = "Tencuieli decorative", DescriereScurta = "Granulat, scoarta de copac, mozaic — in orice culoare si textura.", Iconita = "bi-brush", Ordine = 1 },
                new Serviciu { Id = 2, Titlu = "Termoizolatie fatada", DescriereScurta = "Sisteme complete cu polistiren sau vata minerala pentru confort termic.", Iconita = "bi-layers", Ordine = 2 },
                new Serviciu { Id = 3, Titlu = "Placaje piatra naturala", DescriereScurta = "Piatra naturala sau reconstituita pentru un aspect premium si durabil.", Iconita = "bi-grid-3x3", Ordine = 3 },
                new Serviciu { Id = 4, Titlu = "Vopsitorii exterioare", DescriereScurta = "Vopsele lavabile premium, rezistente la UV si intemperii.", Iconita = "bi-paint-bucket", Ordine = 4 },
                new Serviciu { Id = 5, Titlu = "Glafuri & profile decorative", DescriereScurta = "Montaj glafuri PVC/aluminiu si profile ornamentale.", Iconita = "bi-border-outer", Ordine = 5 },
                new Serviciu { Id = 6, Titlu = "Consultanta & proiectare", DescriereScurta = "Vizualizare 3D gratuita si alegerea celor mai potrivite materiale.", Iconita = "bi-search", Ordine = 6 }
            );

            modelBuilder.Entity<Testimonial>().HasData(
                new Testimonial { Id = 1, NumeClient = "Marian Cernovschi", LocalitateClient = "Suceava", TextRecenzie = "Foarte profesionisti, au terminat la timp si rezultatul arata impecabil. Recomand!", Rating = 5 },
                new Testimonial { Id = 2, NumeClient = "Alina Topardau", LocalitateClient = "Volovat", TextRecenzie = "Oferta corecta, pretul avantajos. Fatada casei arata ca noua. Multumim NicoTik!", Rating = 5 },
                new Testimonial { Id = 3, NumeClient = "Martinescu Alin.", LocalitateClient = "Fratautii Noi", TextRecenzie = "Am facut termoizolatie si tencuiala decorativa. Echipa serioasa, curata si rapida. Nota 10", Rating = 5 }
            );

            modelBuilder.Entity<LucrareRealizata>().HasData(
                new LucrareRealizata { Id = 1, Titlu = "Vila Floresti", Locatie = "Floresti, Cluj", Categorie = "Termoizolatie", Descriere = "Termoizolatie completa cu polistiren grafitat + tencuiala decorativa granulat alb.", AnRealizare = 2023, Suprafata = 380, AfisatPeHomepage = true },
                new LucrareRealizata { Id = 2, Titlu = "Bloc Marasti", Locatie = "Cluj-Napoca", Categorie = "Termoizolatie", Descriere = "Reabilitare termica completa bloc P+4, vata minerala + tencuiala scoarta de copac.", AnRealizare = 2023, Suprafata = 1200, AfisatPeHomepage = true },
                new LucrareRealizata { Id = 3, Titlu = "Casa Baciu", Locatie = "Baciu, Cluj", Categorie = "Placaj piatra", Descriere = "Placaj piatra naturala la soclu + tencuiala decorativa mozaic.", AnRealizare = 2024, Suprafata = 220, AfisatPeHomepage = true }
            );

            modelBuilder.Entity<ServiciuPret>().HasData(
                new ServiciuPret { Id = 1, Nume = "Tencuiala decorativa", Calitate = "Economic", PretMinLeiPeMP = 80, PretMaxLeiPeMP = 110, DescriereInclus = "Tencuiala granulat standard, grunduire inclusa" },
                new ServiciuPret { Id = 2, Nume = "Tencuiala decorativa", Calitate = "Standard", PretMinLeiPeMP = 110, PretMaxLeiPeMP = 150, DescriereInclus = "Tencuiala granulat premium, grunduire si gletuire inclusa" },
                new ServiciuPret { Id = 3, Nume = "Tencuiala decorativa", Calitate = "Premium", PretMinLeiPeMP = 150, PretMaxLeiPeMP = 220, DescriereInclus = "Tencuiala mozaic sau scoarta de copac, materiale top" },
                new ServiciuPret { Id = 4, Nume = "Termoizolatie fatada", Calitate = "Economic", PretMinLeiPeMP = 120, PretMaxLeiPeMP = 160, DescriereInclus = "Polistiren EPS 80, tencuiala finisaj inclusa" },
                new ServiciuPret { Id = 5, Nume = "Termoizolatie fatada", Calitate = "Standard", PretMinLeiPeMP = 160, PretMaxLeiPeMP = 220, DescriereInclus = "Polistiren grafitat EPS 100, tencuiala decorativa inclusa" },
                new ServiciuPret { Id = 6, Nume = "Termoizolatie fatada", Calitate = "Premium", PretMinLeiPeMP = 220, PretMaxLeiPeMP = 320, DescriereInclus = "Vata minerala bazaltica, tencuiala silicatica inclusa" },
                new ServiciuPret { Id = 7, Nume = "Placaj piatra", Calitate = "Economic", PretMinLeiPeMP = 150, PretMaxLeiPeMP = 200, DescriereInclus = "Piatra reconstituita Stegu, montaj inclusa" },
                new ServiciuPret { Id = 8, Nume = "Placaj piatra", Calitate = "Standard", PretMinLeiPeMP = 200, PretMaxLeiPeMP = 280, DescriereInclus = "Piatra naturala calcar sau andezit, montaj inclus" },
                new ServiciuPret { Id = 9, Nume = "Placaj piatra", Calitate = "Premium", PretMinLeiPeMP = 280, PretMaxLeiPeMP = 420, DescriereInclus = "Granit sau marmura naturala, montaj si hidroizolatie incluse" },
                new ServiciuPret { Id = 10, Nume = "Vopsitorie exterioara", Calitate = "Economic", PretMinLeiPeMP = 25, PretMaxLeiPeMP = 40, DescriereInclus = "Vopsea lavabila exterioara, 2 straturi" },
                new ServiciuPret { Id = 11, Nume = "Vopsitorie exterioara", Calitate = "Standard", PretMinLeiPeMP = 40, PretMaxLeiPeMP = 60, DescriereInclus = "Vopsea silicatica premium, grund si 2 straturi" },
                new ServiciuPret { Id = 12, Nume = "Vopsitorie exterioara", Calitate = "Premium", PretMinLeiPeMP = 60, PretMaxLeiPeMP = 90, DescriereInclus = "Vopsea termoizolanta reflectiva, tratament special UV" }
            );

            

            modelBuilder.Entity<Produs>().HasData(
                
                new Produs { Id = 1, Nume = "Tencuiala decorativa granulat 1.5mm", Descriere = "Tencuiala decorativa pe baza de rasini sintetice, granulat 1.5mm, rezistenta la intemperii si UV. Disponibila in orice culoare din paleta RAL.", Categorie = "Tencuieli", Brand = "Baumit", Pret = 185, UnitateMasura = "sac 25kg", Stoc = 120, Recomandat = true },
                new Produs { Id = 2, Nume = "Tencuiala decorativa scoarta de copac 2mm", Descriere = "Tencuiala cu textura scoarta de copac, rezistenta la apa si mucegai. Aspect natural, durabilitate ridicata.", Categorie = "Tencuieli", Brand = "Ceresit", Pret = 210, UnitateMasura = "sac 25kg", Stoc = 80 },
                new Produs { Id = 3, Nume = "Grund de amorsa universala", Descriere = "Grund penetrant pentru suprafete absorbante, imbunatateste aderenta tencuielilor decorative si vopselelor. Diluat cu apa.", Categorie = "Tencuieli", Brand = "Baumit", Pret = 95, UnitateMasura = "bidon 10L", Stoc = 200 },
                
                new Produs { Id = 4, Nume = "Polistiren grafitat EPS 100 (10cm)", Descriere = "Polistiren expandat grafitat, densitate 20kg/m³, grosime 10cm. Λ=0.031 W/mK. Certificat Agrementare Tehnica.", Categorie = "Termoizolatie", Brand = "Austrotherm", Pret = 75, UnitateMasura = "mp", Stoc = 500, Recomandat = true },
                new Produs { Id = 5, Nume = "Vata minerala bazaltica 10cm", Descriere = "Vata minerala bazaltica pentru fatade (ETICS), densitate 80kg/m³. Incombustibila, clasa A1. Grosime 10cm.", Categorie = "Termoizolatie", Brand = "Rockwool", Pret = 110, UnitateMasura = "mp", Stoc = 300 },
                new Produs { Id = 6, Nume = "Adeziv termoizolatie polistiren/vata", Descriere = "Mortar adeziv pentru lipirea si spacluirea sistemelor de termoizolatie ETICS. Rezistant la apa si inghet.", Categorie = "Termoizolatie", Brand = "Ceresit", Pret = 45, UnitateMasura = "sac 25kg", Stoc = 400 },
                new Produs { Id = 7, Nume = "Dibluri pentru termoizolatie (pachet 100 buc)", Descriere = "Dibluri din plastic cu cui metalic pentru fixarea mecanica a placilor de termoizolatie. Lungime 155mm.", Categorie = "Termoizolatie", Brand = "Fischer", Pret = 85, UnitateMasura = "pachet", Stoc = 150 },
                
                new Produs { Id = 8, Nume = "Piatra reconstituita Stegu – Granit Wawel", Descriere = "Placaj piatra reconstituita Stegu, colectia Granit Wawel. Aspect natural, rezistenta la inghet. Grosime 3-5cm.", Categorie = "Placaje", Brand = "Stegu", Pret = 180, UnitateMasura = "mp", Stoc = 90, Recomandat = true },
                new Produs { Id = 9, Nume = "Piatra naturala calcar Roz de Boita", Descriere = "Calcar natural roz, fasonate 10x30cm, grosime 2-3cm. Ideal pentru soclu si accent decorativ fatada.", Categorie = "Placaje", Brand = "Piatra Naturala RO", Pret = 250, UnitateMasura = "mp", Stoc = 45 },
                new Produs { Id = 10, Nume = "Adeziv flexibil pentru piatra naturala", Descriere = "Adeziv ciment flexibil C2TE S1, special pentru piatra naturala si ceramica grea la exterior. Rezista la variatii termice.", Categorie = "Placaje", Brand = "Mapei", Pret = 72, UnitateMasura = "sac 25kg", Stoc = 180 },
                
                new Produs { Id = 11, Nume = "Vopsea lavabila exterioara silicatica", Descriere = "Vopsea silicatica pentru exterior, permeabila la vapori, rezistenta la UV si alge. Nuantabila la orice culoare din paleta RAL.", Categorie = "Vopsele", Brand = "Caparol", Pret = 145, UnitateMasura = "bidon 10L", Stoc = 110, Recomandat = true },
                new Produs { Id = 12, Nume = "Vopsea termoizolanta reflectiva", Descriere = "Vopsea cu microsfere ceramice, reduce transferul termic cu pana la 30%. Ideala pe suprafete deschise la culoare.", Categorie = "Vopsele", Brand = "Isonem", Pret = 320, UnitateMasura = "bidon 10L", Stoc = 40 },
                
                new Produs { Id = 13, Nume = "Glaf PVC exterior alb (lungime 6m)", Descriere = "Glaf PVC rigid pentru exterior, latime 250mm, lungime 6m. Rezistent la UV si intemperii. Culoare alb RAL 9016.", Categorie = "Glafuri", Brand = "Salamander", Pret = 95, UnitateMasura = "buc", Stoc = 60 },
                new Produs { Id = 14, Nume = "Profil de colt cu plasa fibra de sticla", Descriere = "Profil metalic de colt cu plasa din fibra de sticla integrata, pentru armarea colturilor la sisteme de termoizolatie ETICS.", Categorie = "Glafuri", Brand = "Baumit", Pret = 12, UnitateMasura = "ml", Stoc = 1000 },
                
                new Produs { Id = 15, Nume = "Plasa fibra de sticla 160g/mp (rola 50mp)", Descriere = "Plasa din fibra de sticla pentru armare tencuieli si sisteme termoizolante. Greutate 160g/mp, rola 50mp.", Categorie = "Accesorii", Brand = "Vertex", Pret = 220, UnitateMasura = "rola", Stoc = 75 }
            );

            
            modelBuilder.Entity<ComandaProdus>()
                .HasOne(cp => cp.Comanda)
                .WithMany(c => c.LiniiComanda)
                .HasForeignKey(cp => cp.ComandaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ComandaProdus>()
                .HasOne(cp => cp.Produs)
                .WithMany(p => p.LiniiComanda)
                .HasForeignKey(cp => cp.ProdusId)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
