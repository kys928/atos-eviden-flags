using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class KiezeniiConfiguration : IEntityTypeConfiguration<KiezenIIModel>
{
	public void Configure(EntityTypeBuilder<KiezenIIModel> entity)
	{
		entity.HasKey(e => e.Kiezen).HasName("PRIMARY");

		entity.ToTable("keizenii");

		entity.Property(e => e.Kiezen)
			.HasMaxLength(50);
	}
}
