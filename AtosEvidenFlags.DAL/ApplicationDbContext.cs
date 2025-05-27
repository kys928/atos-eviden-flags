using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    /* public ApplicationDbContext() { } */

    /* protected override void OnConfiguring(DbContextOptionsBuilder options) */
    /* { */
    /*     if (!options.IsConfigured) */
    /*     { */
    /*         options.UseMySql( */
    /*             "Server=localhost;Database=atosevidendb;User=root;Password=Dalemski_0547264949;", */
    /*             new MySqlServerVersion(new Version(8, 0, 0)) // adjust version as needed */
    /*         ); */
    /*     } */
    /* } */

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ArtikelModel>().HasKey(a => new { a.ArtikelId, a.Artikelnummer });

        modelBuilder
            .Entity<HerinneringFactuurModel>()
            .HasKey(hf => new { hf.HerinneringId, hf.FactuurId });

        modelBuilder
            .Entity<HerinneringTextModel>()
            .Property(ht => ht.HerinneringTextBrief)
            .HasColumnType("TEXT");

        modelBuilder
            .Entity<PrijsopgaveBedrukteVlaggenModel>()
            .ToTable("PrijsopgaveBedrukteVlaggen");
        modelBuilder
            .Entity<PrijsopgaveVlaggenEnMastenModel>()
            .ToTable("PrijsopgaveVlaggenEnMasten");
        modelBuilder.Entity<OrderVlaggenEnMastenModel>().ToTable("OrderVlaggenEnMasten");

        modelBuilder.Entity<WerknemersModel>().ToTable("Werknemer");
    }

    public DbSet<WerknemersModel> WerknemersModel { get; set; } = null!;
    public DbSet<ArtikelgroepModel> Artikelgroep { get; set; } = null!;
    public DbSet<ArtikelModel> Artikel { get; set; } = null!;
    public DbSet<ArtikelsubgroepModel> Artikelsubgroep { get; set; } = null!;
    public DbSet<BeeldmateriaalModel> Beeldmateriaal { get; set; } = null!;
    public DbSet<BetalingsvormModel> Betalingsvorm { get; set; } = null!;
    public DbSet<DruktypeModel> Druktype { get; set; } = null!;
    public DbSet<FactuurModel> Factuur { get; set; } = null!;
    public DbSet<FactuurRegelsModel> FactuurRegels { get; set; } = null!;
    public DbSet<FactuurTextModel> FactuurText { get; set; } = null!;
    public DbSet<HerinneringFactuurModel> HerinneringFactuur { get; set; } = null!;
    public DbSet<HerinneringModel> Herinnering { get; set; } = null!;
    public DbSet<HerinneringTextModel> HerinneringText { get; set; } = null!;
    public DbSet<HuurcontractModel> Huurcontract { get; set; } = null!;
    public DbSet<HuurcontractRegelsModel> HuurcontractRegels { get; set; } = null!;

    public DbSet<KiezenModel> Keizen { get; set; } = null!;
    public DbSet<KiezenIIModel> KeizenII { get; set; } = null!;
    public DbSet<LeverancierModel> Leverancier { get; set; } = null!;
    public DbSet<LeveringModel> Levering { get; set; } = null!;
    public DbSet<LevertijdModel> LevertijdModel { get; set; } = null!;
    public DbSet<MyCompanyInformationModel> MyCompanyInformation { get; set; } = null!;
    public DbSet<OrderBedrukteVlaggenModel> OrderBedrukteVlaggen { get; set; } = null!;
    public DbSet<OrderBedrukteVlaggenRegelsModel> OrderBedrukteVlaggenRegels { get; set; } = null!;
    public DbSet<OrderBetalingModel> OrderBetaling { get; set; } = null!;
    public DbSet<OrderVlaggenEnMastenModel> OrderVlaggenEnMasten { get; set; } = null!;
    public DbSet<OrderVlaggenEnMastenRegelsModel> OrderVlaggenEnMastenRegels { get; set; } = null!;
    public DbSet<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggen { get; set; } = null!;
    public DbSet<PrijsopgaveBedrukteVlaggenRegelsModel> PrijsopgaveBedrukteVlaggenRegels { get; set; } =
        null!;
    public DbSet<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMasten { get; set; } = null!;
    public DbSet<PrijsopgaveVlaggenEnMastenRegelsModel> PrijsopgaveVlaggenEnMastenRegels { get; set; } =
        null!;
    public DbSet<VlagformaatModel> Vlagformaat { get; set; } = null!;
    public DbSet<KlantModel> Klant { get; set; } = null!;
    public DbSet<AfmetingModel> Afmeting { get; set; } = null!;
    public DbSet<BriefModel> Brief { get; set; } = null!;
    public DbSet<DoeksoortModel> Doeksoort { get; set; } = null!;
    public DbSet<InternetOfferteModel> InternetOfferte { get; set; } = null!;
    public DbSet<InternetOfferteRegelsModel> InternetOfferteRegels { get; set; } = null!;
    public DbSet<MastStokLengteModel> MastStokLengte { get; set; } = null!;
    public DbSet<OrderBevestigingModel> OrderBevestiging { get; set; } = null!;
    public DbSet<PrijslijstModel> Prijslijst { get; set; } = null!;
    public DbSet<ReferentieTextModel> ReferentieText { get; set; } = null!;
    public DbSet<StickerModel> Sticker { get; set; } = null!;
    public DbSet<TransactieModel> Transactie { get; set; } = null!;
    public DbSet<VlagAfwerkingModel> VlagAfwerking { get; set; } = null!;
    public DbSet<VlagMaterialModel> VlagMaterial { get; set; } = null!;
    public DbSet<VlagVerpakkingModel> VlagVerpakking { get; set; } = null!;
    public DbSet<VoorraadTextModel> VoorraadText { get; set; } = null!;
    public DbSet<WinkelverkoopModel> Winkelverkoop { get; set; } = null!;
    public DbSet<WinkelverkoopRegelsModel> WinkelverkoopRegels { get; set; } = null!;
}
