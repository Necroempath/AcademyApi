using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
{
    public void Configure(EntityTypeBuilder<ExamResult> builder)
    {
        builder.HasKey(er => er.ExamId);

        var score = builder.Property(er => er.Score);
        score.IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_ExamResult_Score", "[Score] > 0"));
        
        builder.HasOne(er => er.Exam).WithOne(e => e.ExamResult).HasForeignKey<ExamResult>(er => er.ExamId);
    }
}