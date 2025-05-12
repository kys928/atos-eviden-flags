using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class HerinneringfactuurConfiguration : IEntityTypeConfiguration<HerinneringFactuurModel>
{
	public void Configure(EntityTypeBuilder<HerinneringFactuurModel> entity)
	{
		entity.HasKey(e => e.HerinneringId).HasName("PRIMARY");

		entity.ToTable("herinneringfactuur");
	}
}
