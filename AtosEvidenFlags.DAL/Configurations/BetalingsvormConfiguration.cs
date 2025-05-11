using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BetalingsvormConfiguration : IEntityTypeConfiguration<BetalingsvormModel>
{
	public void Configure(EntityTypeBuilder<BetalingsvormModel> entity)
	{
		entity.HasKey(e => e.BetalingsvormId).HasName("PRIMARY");

		entity.ToTable("betalingsvorms");

		entity.Property(e => e.Betalingsvorm)
			  .IsRequired()
			  .HasMaxLength(50)
			  .HasColumnName("Betalingsvorm");
	}
}
