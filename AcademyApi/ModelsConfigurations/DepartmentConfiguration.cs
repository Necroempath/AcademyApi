using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyApi.ModelsConfigurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.HasKey(x => x.Id);
        
        var name = builder.Property(x => x.Name);
        name.IsRequired();
        name.HasMaxLength(50);
        
        var budget = builder.Property(x => x.Budget);
        budget.IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Department_Budget_Positive", "[Budget] > 0"));
    }
}