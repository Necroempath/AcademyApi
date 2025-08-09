using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> builder)
    {
        builder.HasKey(o => o.Id);
        
        var number = builder.Property(o => o.Number);
        number.IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Office_Number_Positive", "[Number] >= 0"));
        
        var floor = builder.Property(o => o.Floor);
        floor.IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Office_Floor_Positive", "[Floor] >= 0"));

        builder.HasOne(o => o.Instructor).WithOne(i => i.Office).HasForeignKey<Office>(o => o.InstructorId);
    }
}