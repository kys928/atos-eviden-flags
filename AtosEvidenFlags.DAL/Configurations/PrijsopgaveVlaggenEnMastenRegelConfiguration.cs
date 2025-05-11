using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PrijsopgaveVlaggenEnMastenRegelConfiguration : IEntityTypeConfiguration<PrijsopgaveVlaggenEnMastenRegelsModel>
{
	public void Configure(EntityTypeBuilder<PrijsopgaveVlaggenEnMastenRegelsModel> entity)
	{
		entity.ToTable("prijsopgavevlaggenenmastenregels");

		entity.HasKey(e => e.PrijsopgaveRegelId)
			.HasName("PRIMARY");

		entity.HasIndex(e => e.PrijsopgaveId, "FK_PrijsopgaveRegels_Prijsopgave");

		entity.Property(e => e.Artikelnummer)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Inkoopprijs)
			.HasPrecision(10, 2);

		entity.Property(e => e.Omschrijving)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Prijs)
			.HasPrecision(10, 2);

		entity.HasOne(d => d.Prijsopgave)
			.WithMany(p => p.PrijsopgaveVlaggenEnMastenRegelsModel)
			.HasForeignKey(d => d.PrijsopgaveId)
			.HasConstraintName("FK_PrijsopgaveRegels_Prijsopgave");
	}
}
