using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);

        var name = builder.Property(i => i.Name);
        name.IsRequired();
        name.HasMaxLength(30);
        
        var HireDate = builder.Property(i => i.HireDate);
        HireDate.IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Instructor_HireDate", "[HireDate] < GETUTCDATE()"));
        
        builder.HasOne(i => i.Department).WithMany(d => d.Instructors).HasForeignKey(i => i.DepartmentId);
    }
}