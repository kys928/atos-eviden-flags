using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class KlantConfiguration : IEntityTypeConfiguration<KlantModel>
{
	public void Configure(EntityTypeBuilder<KlantModel> entity)
	{
		entity.HasKey(e => e.KlantId).HasName("PRIMARY");

		entity.ToTable("klant");

		entity.Property(e => e.Adres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.BTWnummer)
			.HasMaxLength(50);

		entity.Property(e => e.Contactpersoon)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.EmailAdres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.FactuurAdres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.FactuurContactpersoon)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.FactuurEmail)
			.HasMaxLength(50);

		entity.Property(e => e.FactuurPostcode)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.FactuurWoonplaats)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.FactuurNaam)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Fax)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Geblokkeerd)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.GevondenIn)
			.HasMaxLength(50);

		entity.Property(e => e.Naam)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Notities)
			.HasMaxLength(50);

		entity.Property(e => e.NotitiesContactpersoon)
			.HasMaxLength(50);

		entity.Property(e => e.Postcode)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Telefoon)
			.HasMaxLength(50);

		entity.Property(e => e.Woonplaats)
			.IsRequired()
			.HasMaxLength(50);
	}
}
