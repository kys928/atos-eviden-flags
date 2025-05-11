using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderBetalingConfiguration : IEntityTypeConfiguration<OrderBetalingModel>
{
	public void Configure(EntityTypeBuilder<OrderBetalingModel> entity)
	{
		entity.HasKey(e => e.BetalingId).HasName("PRIMARY");

		entity.ToTable("orderbetaling");

		entity.Property(e => e.Betaling)
			.IsRequired()
			.HasMaxLength(255);
	}
}
