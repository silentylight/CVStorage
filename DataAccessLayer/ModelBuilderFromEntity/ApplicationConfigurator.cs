using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace DataAccessLayer.ModelBuilderFromEntity;

public class ApplicationConfigurator : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Type).IsRequired();
        builder.Property(x => x.Status).IsRequired().HasDefaultValue("Pending");
        builder.Property(x => x.FinishedAt).HasDefaultValue(null);
        
        builder.HasOne(x => x.FromResume)
            .WithMany(x => x.Applications)
            .HasForeignKey(x => x.ResumeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(x => x.FromVacancy)
            .WithMany(x => x.Applications)
            .HasForeignKey(x => x.VacancyId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(x => new{ x.ResumeId, x.VacancyId}).IsUnique();
    }
}