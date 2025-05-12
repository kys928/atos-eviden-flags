using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DruktypeConfiguration : IEntityTypeConfiguration<DruktypeModel>
{
	public void Configure(EntityTypeBuilder<DruktypeModel> entity)
	{
		entity.HasKey(e => e.TypeId).HasName("PRIMARY");

		entity.ToTable("druktype");

		entity.HasIndex(e => e.LeverancierId, "FK_Druktype_Leverancier");

		entity.Property(e => e.Type).HasMaxLength(50);
		entity.Property(e => e.TypeCode).HasMaxLength(50);

		entity.HasOne(d => d.Leverancier)
			  .WithMany(p => p.Druktypes)
			  .HasForeignKey(d => d.LeverancierId)
			  .OnDelete(DeleteBehavior.ClientSetNull)
			  .HasConstraintName("FK_Druktype_Leverancier");
	}
}
