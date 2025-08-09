namespace AcademyApi.Models;

public class Office
{
    public int Id { get; set; }
    public int InstructorId { get; set; }
    public int Number { get; set; }
    public int Floor { get; set; }
    
    public Instructor Instructor { get; set; }
}