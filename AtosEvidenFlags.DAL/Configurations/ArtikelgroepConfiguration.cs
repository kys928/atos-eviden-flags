using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ArtikelgroepConfiguration : IEntityTypeConfiguration<ArtikelgroepModel>
{
	public void Configure(EntityTypeBuilder<ArtikelgroepModel> entity)
	{
		entity.HasKey(e => e.ArtikelGroepId).HasName("PRIMARY");

		entity.ToTable("artikelgroep");

		entity.Property(e => e.Omschrijving)
			  .IsRequired()
			  .HasMaxLength(50);
	}
}
