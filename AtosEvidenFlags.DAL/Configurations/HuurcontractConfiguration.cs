using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class HuurcontractConfiguration : IEntityTypeConfiguration<HuurcontractModel>
{
	public void Configure(EntityTypeBuilder<HuurcontractModel> entity)
	{
		entity.HasKey(e => e.HuurcontractId).HasName("PRIMARY");

		entity.ToTable("huurcontract");

		entity.HasIndex(e => e.KlantId, "FK_Huurcontract_KlantId");
		entity.HasIndex(e => e.WerknemerId, "FK_Huurcontract_Werknemer");

		entity.Property(e => e.Acceptatie)
			.IsRequired()
			.HasMaxLength(255);

		entity.Property(e => e.Afgeleverd)
			.IsRequired()
			.HasMaxLength(255);

		entity.Property(e => e.AfleverAdres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.AfleverContactpersoon)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.AfleverNaam)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.AfleverTelefoon)
			.IsRequired()
			.HasMaxLength(15);

		entity.Property(e => e.AfleverWoonplaats)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Betaling)
			.IsRequired()
			.HasMaxLength(255);

		entity.Property(e => e.Bijzonderheden)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.ContactPersoon)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.EmailAdres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Gefactureerd)
			.IsRequired()
			.HasMaxLength(15);

		entity.Property(e => e.Geprint)
			.IsRequired()
			.HasMaxLength(5);

		entity.Property(e => e.HurenTot).HasMaxLength(6);

		entity.Property(e => e.HurenVanaf).HasMaxLength(6);

		entity.Property(e => e.Notities)
			.IsRequired();

		entity.Property(e => e.OfferteInfo)
			.IsRequired();

		entity.Property(e => e.Orderdatum).HasMaxLength(6);

		entity.HasOne(d => d.Klant)
			.WithMany(p => p.Huurcontract)
			.HasForeignKey(d => d.KlantId)
			.OnDelete(DeleteBehavior.ClientSetNull)
			.HasConstraintName("FK_Huurcontract_KlantId");

		entity.HasOne(d => d.Werknemer)
			.WithMany(p => p.Huurcontract)
			.HasForeignKey(d => d.WerknemerId)
			.HasConstraintName("FK_Huurcontract_Werknemer");
	}
}
