using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace DataAccessLayer.ModelBuilderFromEntity;


public class ResumeConfigurator : IEntityTypeConfiguration<Resume>
{
    public void Configure(EntityTypeBuilder<Resume> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Position).IsRequired();
        builder.HasOne(x => x.Owner).WithMany(x => x.Resumes).HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
    }
}