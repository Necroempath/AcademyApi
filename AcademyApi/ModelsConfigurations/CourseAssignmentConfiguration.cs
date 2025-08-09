using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class CourseAssignmentConfiguration : IEntityTypeConfiguration<CourseAssignment>
{
    public void Configure(EntityTypeBuilder<CourseAssignment> builder)
    {
        builder.HasKey(x => new {x.CourseId, x.InstructorId});
        
        builder.HasOne(ca => ca.Course).WithMany(c => c.CourseAssignments).HasForeignKey(x => x.CourseId);
        builder.HasOne(ca => ca.Instructor).WithMany(i => i.CourseAssignments).HasForeignKey(x => x.InstructorId);
    }
}