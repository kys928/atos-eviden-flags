using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class KiezenConfiguration : IEntityTypeConfiguration<KiezenModel>
{
	public void Configure(EntityTypeBuilder<KiezenModel> entity)
	{
		entity.HasKey(e => e.Kiezen).HasName("PRIMARY");

		entity.ToTable("kiezen");

		entity.Property(e => e.Kiezen)
			.HasMaxLength(50);
	}
}
