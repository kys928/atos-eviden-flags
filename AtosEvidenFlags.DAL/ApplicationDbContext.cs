using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
	public DbSet<WerknemersModel> WerknemersModel { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
	public DbSet<ArtikelgroepModel> Artikelgroep { get; set; }
	public DbSet<ArtikelModel> Artikel { get; set; }
	public DbSet<ArtikelsubgroepModel> Artikelsubgroep { get; set; }
	public DbSet<BeeldmateriaalModel> Beeldmateriaal { get; set; }
	public DbSet<BetalingsvormModel> Betalingsvorm { get; set; }
	public DbSet<DruktypeModel> Druktype { get; set; }
	public DbSet<FactuurModel> Factuur { get; set; }
	public DbSet<FactuurRegelsModel> FactuurRegels { get; set; }
	public DbSet<FactuurTextModel> FactuurText { get; set; }
	public DbSet<HerinneringFactuurModel> HerinneringFactuur { get; set; }
	public DbSet<HerinneringModel> Herinnering { get; set; }
	public DbSet<HerinneringTextModel> HerinneringText { get; set; }
	public DbSet<HuurcontractModel> Huurcontract { get; set; }
	public DbSet<HuurcontractRegelsModel> HuurcontractRegels { get; set; }
	// public DbSet<KeizenModel> Keizen { get; set; }
	// public DbSet<KeizenIIModel> KeizenII { get; set; }
	public DbSet<KlantModel> Klant { get; set; }
	public DbSet<LeverancierModel> Leverancier { get; set; }
	public DbSet<LeveringModel> Levering { get; set; }
	public DbSet<LevertijdModel> LevertijdModel { get; set; }
	public DbSet<MyCompanyInformationModel> MyCompanyInformation { get; set; }
	public DbSet<OrderBedrukteVlaggenModel> OrderBedrukteVlaggen { get; set; }
	public DbSet<OrderBedrukteVlaggenRegelsModel> OrderBedrukteVlaggenRegels { get; set; }
	public DbSet<OrderBetalingModel> OrderBetaling { get; set; }
	public DbSet<OrderVlaggenEnMastenModel> OrderVlaggenEnMasten { get; set; }
	public DbSet<OrderVlaggenEnMastenRegelsModel> OrderVlaggenEnMastenRegels { get; set; }
	public DbSet<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggen { get; set; }
	public DbSet<PrijsopgaveBedrukteVlaggenRegelsModel> PrijsopgaveBedrukteVlaggenRegels { get; set; }
	public DbSet<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMasten { get; set; }
	public DbSet<PrijsopgaveVlaggenEnMastenRegelsModel> PrijsopgaveVlaggenEnMastenRegels { get; set; }
	public DbSet<VlagformaatModel> Vlagformaat { get; set; }
	public DbSet<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMastenModel { get; set; }
	public DbSet<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggenModel { get; set; }
	
}
