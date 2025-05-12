using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderVlaggenEnMastenRegelConfiguration : IEntityTypeConfiguration<OrderVlaggenEnMastenRegelsModel>
{
	public void Configure(EntityTypeBuilder<OrderVlaggenEnMastenRegelsModel> entity)
	{
		entity.ToTable("ordervlaggenenmastenregels");

		entity.HasKey(e => e.OrderRegelId).HasName("PRIMARY");

		entity.HasIndex(e => e.OrderId, "FK_OrderRegels_Order");

		entity.Property(e => e.Artikelnummer)
			.IsRequired()
			.HasMaxLength(50);
		entity.Property(e => e.Omschrijving)
			.IsRequired()
			.HasMaxLength(50);

		entity.HasOne(d => d.Order)
			.WithMany(p => p.OrderVlaggenEnMastenRegelsModel)
			.HasForeignKey(d => d.OrderId)
			.HasConstraintName("FK_OrderRegels_Order");
	}
}
