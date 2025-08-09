using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.HasKey(sp => sp.Id);
        
        var bio = builder.Property(sp => sp.Bio);
        bio.IsRequired();
        bio.HasMaxLength(100);
        
        var adress = builder.Property(sp => sp.Address);
        adress.IsRequired();
        adress.HasMaxLength(100);
        
        builder.HasOne(sp => sp.Student).WithOne(s => s.StudentProfile).HasForeignKey<StudentProfile>(sp => sp.StudentId);
    }
}