using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderVlaggenEnMastenConfiguration : IEntityTypeConfiguration<OrderVlaggenEnMastenModel>
{
    public void Configure(EntityTypeBuilder<OrderVlaggenEnMastenModel> entity)
    {
        entity.HasKey(e => e.OrderId).HasName("PRIMARY");

        entity.ToTable("ordervlaggenenmasten");

        entity.HasIndex(e => e.WerknemerId, "FK_OrderVlaggenEnMasten_Werknemer");

        entity.HasIndex(e => e.KlantId, "IX_OrderVlaggenEnMasten_KlantId");

        entity.Property(e => e.Afgeleverd).IsRequired().HasMaxLength(50);
        entity.Property(e => e.AfleverAdres).IsRequired().HasMaxLength(50);
        entity.Property(e => e.AfleverContactpersoon).IsRequired().HasMaxLength(50);
        entity.Property(e => e.AfleverNaam).IsRequired().HasMaxLength(50);
        entity.Property(e => e.AfleverPostcode).IsRequired().HasMaxLength(50);
        entity.Property(e => e.AfleverTelefoon).HasMaxLength(50);
        entity.Property(e => e.AfleverWoonplaats).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Afleverdatum).HasMaxLength(6);
        entity.Property(e => e.Betaling).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Bevestiging).IsRequired().HasMaxLength(255);
        entity.Property(e => e.Bijzonderheden).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Contactpersoon).IsRequired().HasMaxLength(50);
        entity.Property(e => e.EmailAdres).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Gefactureerd).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Geprint).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Notities).IsRequired();
        entity.Property(e => e.Orderdatum).HasMaxLength(6);
        entity.Property(e => e.Ordernummer).IsRequired().HasMaxLength(50);

        entity
            .HasOne(d => d.Klant)
            .WithMany(p => p.OrderVlaggenEnMasten)
            .HasForeignKey(d => d.KlantId)
            .HasConstraintName("FK_OrderVlaggenEnMasten_Klant_KlantId");

        entity
            .HasOne(d => d.Werknemer)
            .WithMany(p => p.OrderVlaggenEnMastenModel)
            .HasForeignKey(d => d.WerknemerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_OrderVlaggenEnMasten_Werknemer");
    }
}
