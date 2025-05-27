using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PrijsopgaveBedrukteVlaggenRegelConfiguration : IEntityTypeConfiguration<PrijsopgaveBedrukteVlaggenRegelsModel>
{
	public void Configure(EntityTypeBuilder<PrijsopgaveBedrukteVlaggenRegelsModel> entity)
	{
		entity.ToTable("prijsopgavebedruktevlaggenregels");

		entity.HasKey(e => e.PrijsopgaveRegelId)
			.HasName("PRIMARY");

		entity.HasIndex(e => e.PrijsopgaveId, "FK_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveId");

		entity.Property(e => e.Inkoopprijs)
			.HasPrecision(10, 2);

		entity.Property(e => e.Prijs)
			.HasPrecision(10, 2);

		entity.Property(e => e.Type)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Formaat)
			.IsRequired()
			.HasMaxLength(50);

		entity.HasOne(d => d.Prijsopgave)
			.WithMany(p => p.PrijsopgaveBedrukteVlaggenRegelsModel)
			.HasForeignKey(d => d.PrijsopgaveId)
			.HasConstraintName("FK_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveId");
	}
}
