using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class MyCompanyInformationConfiguration : IEntityTypeConfiguration<MyCompanyInformationModel>
{
	public void Configure(EntityTypeBuilder<MyCompanyInformationModel> entity)
	{
		entity.HasKey(e => e.SetupId).HasName("PRIMARY");

		entity.ToTable("mycompanyinformation");

		entity.Property(e => e.Address)
			.IsRequired()
			.HasMaxLength(255);

		entity.Property(e => e.City)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.CompanyName)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.Country)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.EmailAdres)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.FaxNumber)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.PhoneNumber)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.PostalCode)
			.IsRequired()
			.HasMaxLength(50);

		entity.Property(e => e.StateOrProvince)
			.IsRequired()
			.HasMaxLength(50);
	}
}
