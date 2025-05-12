using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FactuurtextConfiguration : IEntityTypeConfiguration<FactuurTextModel>
{
	public void Configure(EntityTypeBuilder<FactuurTextModel> entity)
	{
		entity.HasKey(e => e.FactuurTextId).HasName("PRIMARY");

		entity.ToTable("factuurtext");

		entity.Property(e => e.FactuurText)
			  .IsRequired()
			  .HasMaxLength(255)
			  .HasColumnName("FactuurText");
	}
}
