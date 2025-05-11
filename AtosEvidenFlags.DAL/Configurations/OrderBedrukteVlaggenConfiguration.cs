using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderBedrukteVlaggenConfiguration : IEntityTypeConfiguration<OrderBedrukteVlaggenModel>
{
	public void Configure(EntityTypeBuilder<OrderBedrukteVlaggenModel> entity)
	{
		entity.HasKey(e => e.OrderId).HasName("PRIMARY");

		entity.ToTable("orderbedruktevlaggen");

		entity.HasIndex(e => e.KlantId, "IX_OrderBedrukteVlaggen_KlantId");

		entity.HasIndex(e => e.WerknemerId, "IX_OrderBedrukteVlaggen_WerknemerId");

		entity.Property(e => e.Afleverdatum).HasMaxLength(6);

		entity.Property(e => e.Afwerking)
			.IsRequired()
			.HasMaxLength(255);

		entity.Property(e => e.Beeldmateriaal).HasMaxLength(50);

		entity.Property(e => e.Betaling)
			.IsRequired()
			.HasMaxLength(255);

		entity.Property(e => e.Bevestiging)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Bijzonderheden).HasMaxLength(50);

		entity.Property(e => e.Contactpersoon)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.EmailAdres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Gefactureerd)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Label)
			.IsRequired()
			.HasMaxLength(3);

		entity.Property(e => e.Levering).HasMaxLength(50);

		entity.Property(e => e.LokatieVlag).HasMaxLength(255);

		entity.Property(e => e.Materiaal)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.NaamVlag)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Orderdatum).HasMaxLength(6);

		entity.Property(e => e.Ordernummer)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Produktiedatum).HasMaxLength(6);

		entity.Property(e => e.Sticker).HasMaxLength(50);

		entity.Property(e => e.Verpakking)
			.IsRequired()
			.HasMaxLength(50);

		entity.HasOne(d => d.Klant).WithMany(p => p.OrderBedrukteVlaggen)
			.HasForeignKey(d => d.KlantId)
			.HasConstraintName("FK_OrderBedrukteVlaggen_Klant_KlantId");
	}
}
