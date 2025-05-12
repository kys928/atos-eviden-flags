using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class HerinneringConfiguration : IEntityTypeConfiguration<HerinneringModel>
{
	public void Configure(EntityTypeBuilder<HerinneringModel> entity)
	{
		entity.HasKey(e => e.HerinneringId).HasName("PRIMARY");

		entity.ToTable("herinnering");

		entity.HasIndex(e => e.KlantId, "FK_Herinnering_KlantId");
		entity.HasIndex(e => e.WerknemerId, "FK_Herinnering_WerknemerId");

		entity.Property(e => e.BriefTerAttentieVan)
			  .IsRequired()
			  .HasMaxLength(50);
		entity.Property(e => e.EmailAdres)
			  .IsRequired()
			  .HasMaxLength(50);
		entity.Property(e => e.FactuurAdres)
			  .IsRequired()
			  .HasMaxLength(50);
		entity.Property(e => e.FactuurNaam)
			  .IsRequired()
			  .HasMaxLength(50);
		entity.Property(e => e.FactuurPostcode)
			  .IsRequired()
			  .HasMaxLength(50);
		entity.Property(e => e.FactuurWoonplaats)
			  .IsRequired()
			  .HasMaxLength(50);
		entity.Property(e => e.HerinneringText)
			  .IsRequired();
		entity.Property(e => e.Herinneringdatum)
			  .HasMaxLength(6);
		entity.Property(e => e.Onderwerp)
			  .HasMaxLength(50);

		entity.HasOne(d => d.Klant)
			  .WithMany(p => p.Herinnering)
			  .HasForeignKey(d => d.KlantId)
			  .OnDelete(DeleteBehavior.ClientSetNull)
			  .HasConstraintName("FK_Herinnering_KlantId");

		entity.HasOne(d => d.Werknemer)
			  .WithMany(p => p.Herinnerings)
			  .HasForeignKey(d => d.WerknemerId)
			  .OnDelete(DeleteBehavior.ClientSetNull)
			  .HasConstraintName("FK_Herinnering_WerknemerId");
	}
}
