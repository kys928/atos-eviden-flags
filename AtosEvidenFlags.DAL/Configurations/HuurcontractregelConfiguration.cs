using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class HuurcontractregelConfiguration : IEntityTypeConfiguration<HuurcontractRegelsModel>
{
	public void Configure(EntityTypeBuilder<HuurcontractRegelsModel> entity)
	{
		entity.ToTable("huurcontractregels");

		entity.HasKey(e => e.HuurcontractRegelId).HasName("PRIMARY");

		entity.HasIndex(e => e.HuurcontractId, "FK_Huurcontractregels_Huurcontract");

		entity.Property(e => e.Artikelnummer)
			.IsRequired()
			.HasMaxLength(20);

		entity.Property(e => e.Notities)
			.IsRequired();

		entity.Property(e => e.Omschrijving)
			.IsRequired()
			.HasMaxLength(50);

		entity.HasOne(d => d.Huurcontract)
			.WithMany(p => p.Huurcontractregels)
			.HasForeignKey(d => d.HuurcontractId)
			.HasConstraintName("FK_Huurcontractregels_Huurcontract");
	}
}
