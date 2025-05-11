using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LeveringConfiguration : IEntityTypeConfiguration<LeveringModel>
{
	public void Configure(EntityTypeBuilder<LeveringModel> entity)
	{
		entity.HasKey(e => e.LeveringId).HasName("PRIMARY");

		entity.ToTable("levering");

		entity.Property(e => e.Levering)
			.IsRequired()
			.HasMaxLength(50)
			.HasColumnName("Levering");
	}
}
