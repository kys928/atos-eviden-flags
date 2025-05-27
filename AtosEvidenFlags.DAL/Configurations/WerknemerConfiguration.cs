using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class WerknemerConfiguration : IEntityTypeConfiguration<WerknemersModel>
{
	public void Configure(EntityTypeBuilder<WerknemersModel> entity)
	{
		entity.HasKey(e => e.WerknemerId)
			.HasName("PRIMARY");

		entity.ToTable("werknemer");

		entity.Property(e => e.WerknemerId)
			.ValueGeneratedNever();

		entity.Property(e => e.Ondergetekende)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Werknemer)
			.IsRequired()
			.HasMaxLength(50)
			.HasColumnName("Werknemer");
	}
}
