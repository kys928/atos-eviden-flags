using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BeeldmateriaalConfiguration : IEntityTypeConfiguration<BeeldmateriaalModel>
{
	public void Configure(EntityTypeBuilder<BeeldmateriaalModel> entity)
	{
		entity.HasKey(e => e.BeeldmateriaalId).HasName("PRIMARY");

		entity.ToTable("beeldmateriaal");

		entity.Property(e => e.Beeldmateriaal)
			  .IsRequired()
			  .HasMaxLength(50)
			  .HasColumnName("Beeldmateriaal");
	}
}
