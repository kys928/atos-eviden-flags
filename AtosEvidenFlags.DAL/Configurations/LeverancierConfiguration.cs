using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LeverancierConfiguration : IEntityTypeConfiguration<LeverancierModel>
{
	public void Configure(EntityTypeBuilder<LeverancierModel> entity)
	{
		entity.HasKey(e => e.LeverancierId).HasName("PRIMARY");

		entity.ToTable("leverancier");

		entity.Property(e => e.Adres)
			.HasMaxLength(50);

		entity.Property(e => e.Contactpersoon)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.EmailAdres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Fax)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Naam)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Notities)
			.IsRequired();

		entity.Property(e => e.Postcode)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Telefoon)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Woonplaats)
			.IsRequired()
			.HasMaxLength(50);
	}
}
