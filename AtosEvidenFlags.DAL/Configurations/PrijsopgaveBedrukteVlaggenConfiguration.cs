using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PrijsopgaveBedrukteVlaggenConfiguration
    : IEntityTypeConfiguration<PrijsopgaveBedrukteVlaggenModel>
{
    public void Configure(EntityTypeBuilder<PrijsopgaveBedrukteVlaggenModel> entity)
    {
        entity.HasKey(e => e.PrijsopgaveId).HasName("PRIMARY");

        entity.ToTable("prijsopgavebedruktevlaggen");

        entity.HasIndex(e => e.KlantId, "FK_PrijsopgaveBedrukteVlaggen_KlantId");

        entity.HasIndex(e => e.WerknemerId, "FK_Prijsopgave_Werknemer");

        entity.Property(e => e.Afwerking).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Bijzonderheden).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Contactpersoon).IsRequired().HasMaxLength(50);

        entity.Property(e => e.DatumPrijsopgave).HasMaxLength(6);

        entity.Property(e => e.EmailAdres).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Geprint).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Levertijd).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Materiaal).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Notities).IsRequired().HasMaxLength(50);

        entity.Property(e => e.OfferteInfo).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Verpakking).IsRequired().HasMaxLength(50);

        entity
            .HasOne(d => d.Klant)
            .WithMany(p => p.PrijsopgaveBedrukteVlaggen)
            .HasForeignKey(d => d.KlantId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_PrijsopgaveBedrukteVlaggen_KlantId");

        entity
            .HasOne(d => d.Werknemer)
            .WithMany(p => p.PrijsopgaveBedrukteVlaggenModel)
            .HasForeignKey(d => d.WerknemerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Prijsopgave_Werknemer");
    }
}
