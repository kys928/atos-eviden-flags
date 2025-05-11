using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ArtikelConfiguration : IEntityTypeConfiguration<ArtikelModel>
{
	public void Configure(EntityTypeBuilder<ArtikelModel> entity)
	{
		entity.HasKey(e => e.ArtikelId).HasName("PRIMARY");

		entity.ToTable("artikel");

		entity.Property(e => e.ActieTot).HasMaxLength(6);
		entity.Property(e => e.ActieVan).HasMaxLength(6);
		entity.Property(e => e.Afbeelding).HasMaxLength(50);
		entity.Property(e => e.Artikelnummer).HasMaxLength(50);
		entity.Property(e => e.DatumWijziging).HasMaxLength(6);
		entity.Property(e => e.Omschrijving).HasMaxLength(50);
		entity.Property(e => e.OmschrijvingLang).HasMaxLength(255);
		entity.Property(e => e.OmschrijvingVoorKoppeling).HasMaxLength(50);
		entity.Property(e => e.Verzendkosten).HasMaxLength(50);
		entity.Property(e => e.VoorraadArtikel)
			  .IsRequired()
			  .HasMaxLength(50);
	}
}
