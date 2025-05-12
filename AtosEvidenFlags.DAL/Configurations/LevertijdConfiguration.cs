using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LevertijdConfiguration : IEntityTypeConfiguration<LevertijdModel>
{
	public void Configure(EntityTypeBuilder<LevertijdModel> entity)
	{
		entity.HasKey(e => e.LevertijdId).HasName("PRIMARY");

		entity.ToTable("levertijd");

		entity.Property(e => e.Levertijd)
			.IsRequired()
			.HasMaxLength(50)
			.HasColumnName("Levertijd");
	}
}
