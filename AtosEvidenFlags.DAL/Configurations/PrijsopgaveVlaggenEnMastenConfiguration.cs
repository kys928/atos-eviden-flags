using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PrijsopgaveVlaggenEnMastenConfiguration
    : IEntityTypeConfiguration<PrijsopgaveVlaggenEnMastenModel>
{
    public void Configure(EntityTypeBuilder<PrijsopgaveVlaggenEnMastenModel> entity)
    {
        entity.HasKey(e => e.PrijsopgaveId).HasName("PRIMARY");

        entity.ToTable("prijsopgavevlaggenenmasten");

        entity.HasIndex(e => e.KlantId, "FK_PrijsopgaveVlaggenEnMasten_KlantId");

        entity.HasIndex(e => e.WerknemerId, "FK_PrijsopgaveVlaggenEnMasten_WerknemerId");

        entity.Property(e => e.Bijzonderheden).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Contactpersoon).IsRequired().HasMaxLength(50);

        entity.Property(e => e.DatumPrijsopgave).HasMaxLength(6);

        entity.Property(e => e.EmailAdres).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Geprint).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Levertijd).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Notities).IsRequired();

        entity.Property(e => e.OfferteInfo).IsRequired().HasMaxLength(50);

        entity.Property(e => e.Template).IsRequired().HasMaxLength(50);

        entity
            .HasOne(d => d.Klant)
            .WithMany(p => p.PrijsopgaveVlaggenEnMasten)
            .HasForeignKey(d => d.KlantId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_PrijsopgaveVlaggenEnMasten_KlantId");

        entity
            .HasOne(d => d.Werknemer)
            .WithMany(p => p.PrijsopgaveVlaggenEnMastenModel)
            .HasForeignKey(d => d.WerknemerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_PrijsopgaveVlaggenEnMasten_WerknemerId");
    }
}
