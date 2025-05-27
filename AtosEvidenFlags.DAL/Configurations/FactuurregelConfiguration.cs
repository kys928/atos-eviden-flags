using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FactuurregelConfiguration : IEntityTypeConfiguration<FactuurRegelsModel>
{
	public void Configure(EntityTypeBuilder<FactuurRegelsModel> entity)
	{
		entity.ToTable("factuurregels");
		entity.HasKey(e => e.FactuurregelId).HasName("PRIMARY");

		entity.HasIndex(e => e.FactuurId, "FK_Factuurregels_Factuur");

		entity.Property(e => e.Artikelnummer)
			  .IsRequired()
			  .HasMaxLength(20);

		entity.Property(e => e.Omschrijving)
			  .HasMaxLength(70);

		entity.HasOne(d => d.Factuur)
			  .WithMany(p => p.Factuurregels)
			  .HasForeignKey(d => d.FactuurId)
			  .HasConstraintName("FK_Factuurregels_Factuur");
	}
}
