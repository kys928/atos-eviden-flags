using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class VlagformaatConfiguration : IEntityTypeConfiguration<VlagformaatModel>
{
	public void Configure(EntityTypeBuilder<VlagformaatModel> entity)
	{
		entity.HasKey(e => e.FormaatId)
			.HasName("PRIMARY");

		entity.ToTable("vlagformaat");

		entity.Property(e => e.Formaat)
			.IsRequired()
			.HasMaxLength(50);
	}
}
