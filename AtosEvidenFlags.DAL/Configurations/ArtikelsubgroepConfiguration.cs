using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ArtikelsubgroepConfiguration : IEntityTypeConfiguration<ArtikelsubgroepModel>
{
	public void Configure(EntityTypeBuilder<ArtikelsubgroepModel> entity)
	{
		entity.HasKey(e => e.ArtikelsubgroepId).HasName("PRIMARY");

		entity.ToTable("artikelsubgroep");

		entity.Property(e => e.Omschrijving)
			  .IsRequired()
			  .HasMaxLength(50);
	}
}
