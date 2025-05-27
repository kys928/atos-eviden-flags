using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderBedrukteVlaggenRegelConfiguration : IEntityTypeConfiguration<OrderBedrukteVlaggenRegelsModel>
{
	public void Configure(EntityTypeBuilder<OrderBedrukteVlaggenRegelsModel> entity)
	{
		entity.ToTable("orderbedruktevlaggenregels");

		entity.HasKey(e => e.OrderRegelId).HasName("PRIMARY");

		entity.HasIndex(e => e.OrderId, "FK_orderbedruktevlaggenregels_orderbedruktevlaggen");

		entity.Property(e => e.Afbeelding).HasMaxLength(50);

		entity.Property(e => e.ExtraLevering).HasMaxLength(70);

		entity.Property(e => e.ExtraLeveringPrijs).HasPrecision(10, 2);

		entity.Property(e => e.Formaat)
			.IsRequired()
			.HasMaxLength(255);

		entity.Property(e => e.Inkoopprijs).HasPrecision(10, 2);

		entity.Property(e => e.Kleuren)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Prijs).HasPrecision(10, 2);

		entity.Property(e => e.Type)
			.IsRequired()
			.HasMaxLength(50);

		entity.HasOne(d => d.Order).WithMany(p => p.OrderBedrukteVlaggenRegelsModel)
			.HasForeignKey(d => d.OrderId)
			.OnDelete(DeleteBehavior.ClientSetNull)
			.HasConstraintName("FK_orderbedruktevlaggenregels_orderbedruktevlaggen");
	}
}
