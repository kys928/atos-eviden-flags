using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FactuurConfiguration : IEntityTypeConfiguration<FactuurModel>
{
    public void Configure(EntityTypeBuilder<FactuurModel> entity)
    {
        entity.HasKey(e => e.FactuurId).HasName("PRIMARY");

        entity.ToTable("factuur");

        entity.HasIndex(e => e.KlantId, "FK_Factuur_Klant");

        entity.Property(e => e.BTWnummer).HasMaxLength(50);
        entity.Property(e => e.Betaald).IsRequired().HasMaxLength(5);
        entity.Property(e => e.Betaling).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Contactpersoon).HasMaxLength(50);
        entity.Property(e => e.DigitaalGeprint).IsRequired().HasMaxLength(5);
        entity.Property(e => e.EmailAdres).HasMaxLength(50);
        entity.Property(e => e.FactuurAdres).IsRequired().HasMaxLength(50);
        entity.Property(e => e.FactuurContactpersoon).IsRequired().HasMaxLength(50);
        entity.Property(e => e.FactuurNaam).IsRequired().HasMaxLength(50);
        entity.Property(e => e.FactuurPostcode).IsRequired().HasMaxLength(50);
        entity.Property(e => e.FactuurReferentie).IsRequired().HasMaxLength(50);
        entity.Property(e => e.FactuurText).IsRequired();
        entity.Property(e => e.FactuurWoonplaats).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Factuurdatum).HasMaxLength(6);
        entity.Property(e => e.Geprint).IsRequired().HasMaxLength(5);
        entity.Property(e => e.Verstuurd).IsRequired().HasMaxLength(5);
        entity.Property(e => e.Vervaldatum).HasMaxLength(6);

        entity
            .HasOne(d => d.Klant)
            .WithMany(p => p.Factuur)
            .HasForeignKey(d => d.KlantId)
            .HasConstraintName("FK_Factuur_Klant");
    }
}
