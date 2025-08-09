using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.HasOne(e => e.Course).WithMany(c => c.Exams).HasForeignKey(e => e.CourseId);
        
        var date = builder.Property(e => e.Date);
        date.IsRequired();
        
        var score = builder.Property(e => e.MaxScore);
        score.IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Exam_Score_Positive", "[MaxScore] > 0"));
        
        builder.HasOne(e => e.Course).WithMany(c => c.Exams).HasForeignKey(e => e.CourseId); 
    }
}