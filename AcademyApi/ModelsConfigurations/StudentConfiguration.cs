using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(x => x.Id);
        
        var name = builder.Property(x => x.Name);
        name.IsRequired();
        name.HasMaxLength(30);

        var email = builder.Property(x => x.Email);
        email.IsRequired();
        email.HasMaxLength(100);
        builder.HasIndex(x => x.Email).IsUnique();
        
        var birthDate = builder.Property(x => x.BirthDate);
        birthDate.IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Student_BirthDate", "[BirthDate] <= DATEADD(YEAR, -16, GETUTCDATE())"));
        
        builder.HasOne(s => s.StudentProfile).WithOne(s => s.Student).HasForeignKey<StudentProfile>(s => s.StudentId);
    }
}