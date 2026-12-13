using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace DataAccessLayer.ModelBuilderFromEntity;

public class VacancyConfigurator : IEntityTypeConfiguration<Vacancy>
{
    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired();
        builder.HasOne(x => x.Owner).WithMany(x => x.Vacancies).HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
    }
}