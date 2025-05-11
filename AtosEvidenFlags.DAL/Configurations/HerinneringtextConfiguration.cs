using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class HerinneringtextConfiguration : IEntityTypeConfiguration<HerinneringTextModel>
{
	public void Configure(EntityTypeBuilder<HerinneringTextModel> entity)
	{
		entity.HasKey(e => e.HerinneringTextId).HasName("PRIMARY");

		entity.ToTable("herinneringtext");

		entity.Property(e => e.HerinneringText)
			.IsRequired()
			.HasMaxLength(50)
			.HasColumnName("HerinneringText");

		entity.Property(e => e.HerinneringTextBrief).IsRequired();
	}
}
