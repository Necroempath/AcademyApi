namespace AcademyApi.Models;

public class Instructor
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Name { get; set; }
    public DateTime HireDate { get; set; }
    
    public Office Office { get; set; }
    public Department Department { get; set; }
    
    public ICollection<CourseAssignment> CourseAssignments { get; set; }
}