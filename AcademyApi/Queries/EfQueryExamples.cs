using System.Windows.Media.Imaging;
using AcademyApi.Data;
using AcademyApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademyApi.Queries;

public class EfQueryExamples
{
    private readonly AppDbContext _context = App.Container.GetInstance<AppDbContext>();

    public void QueryExample()
    {
        // 1. Select [name] and [email] of students, whose [studentProfile].[address] contains 'street'
        // Eager loading
        _context.Students.Include(s => s.StudentProfile)
            .Where(s => s.StudentProfile != null && s.StudentProfile.Address.Contains("street"))
            .Select(s => new { s.Name, s.Email });

        // Explicit loading
        var students = _context.Students.ToList();

        foreach (var student in students)
        {
            _context.Entry(student).Reference(s => s.StudentProfile).Load();
        }

        students.Where(s => s.StudentProfile != null && s.StudentProfile.Address.Contains("street"))
            .Select(s => new { s.Name, s.Email });

        // 2. Select [name] and [email] of students, whose [course].[credit] >= 5
        //Eager loading
        _context.Students.Include(s => s.Enrollments)
            .ThenInclude(e => e.Course).Where(s => s.Enrollments.Any(e => e.Course.Credit >= 5))
            .Select(s => new { s.Name, s.Email });

        // Explicit loading
        foreach (var student in students)
        {
            _context.Entry(student).Collection(s => s.Enrollments).Load();

            foreach (var enrollment in student.Enrollments)
            {
                _context.Entry(enrollment).Reference(e => e.Course).Load();
            }
        }

        students.Where(s => s.Enrollments.Any(e => e.Course.Credit >= 5))
            .Select(s => new { s.Name, s.Email }).Distinct();

        // 3. Select title of courses, where assigned instructor's name match specified pattern

        // Eager loading
        _context.Courses.Include(c => c.CourseAssignments)
            .ThenInclude(ca => ca.Instructor)
            .Where(c => c.CourseAssignments.Any(ca => ca.Instructor.Name.Contains("hin")))
            .Select(c => c.Title);
        
        //Explicit loading
        var courses = _context.Courses.ToList();

        foreach (var course in courses)
        {
            _context.Entry(course).Collection(c => c.CourseAssignments).Load();

            foreach (var courseAssignment in course.CourseAssignments)
            {
                _context.Entry(courseAssignment).Reference(ca => ca.Instructor).Load();
            }
        }
        
        courses.Where(c => c.CourseAssignments.Any(ca => ca.Instructor.Name.Contains("hin")))
            .Select(c => c.Title);
        
        // 4. Select name of instructors, whose office number is even
        // Eager loading
        _context.Instructors.Include(i => i.Office)
            .Where(i => i.Office.Number % 2 == 0)
            .Select(i => i.Name);
        
        // Explicit loading
        var instructors = _context.Instructors.ToList();

        foreach (var instructor in instructors)
        {
            _context.Entry(instructor).Reference(i => i.Office).Load();
        }
        
        instructors.Where(i => i.Office.Number % 2 == 0)
            .Select(i => i.Name);
        
        // 5. Select title of all courses, in the departments, which budget is more than 15000
        // Eager loading
        
        _context.Courses.Include(c => c.Department)
            .Where(c => c.Department.Budget > 15000)
            .Select(c => c.Title);
        
        //Explicit loading

        foreach (var course in courses)
        {
            _context.Entry(course).Reference(c => c.Department).Load();
        }
        
        courses.Where(c => c.Department.Budget > 15000)
            .Select(c => c.Title);
        
        // 6. Select title of courses, which exams maxScore is under 100
        // Eager loading
        
        _context.Courses.Include(c => c.Exams)
            .Where(c => c.Exams.Any(e => e.MaxScore < 100))
            .Select(c => c.Title);
        
        // Explicit loading

        foreach (var course in courses)
        {
            _context.Entry(course).Collection(c => c.Exams).Load();
        }
        
        courses.Where(c => c.Exams.Any(e => e.MaxScore < 100))
            .Select(c => c.Title);
        
        // 7. Select students name and email, whose exam result score is above 57 and exam date before this year.
        // Eager loading
        
        _context.Students.Include(s => s.ExamResults)
            .ThenInclude(er => er.Exam).Where(s => s.ExamResults.Any(er => er.Score > 57 && er.Exam.Date.Year < DateTime.Today.Year))
            .Select(s => new { s.Name, s.Email });
        
        // Explicit loading

        foreach (var student in students)
        {
            _context.Entry(student).Collection(s => s.ExamResults).Load();

            foreach (var result in student.ExamResults)
            {
                _context.Entry(result).Reference(r => r.Exam).Load();
            }
        }
        
        students.Where(s => s.ExamResults.Any(er => er.Score > 57 && er.Exam.Date.Year < DateTime.Today.Year))
            .Select(s => new { s.Name, s.Email });
        
        // 8. Select name and email of students, enrolled in 'Algorithm' course, whose exams were held this month
        // Eager loading
        _context.Students.Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .ThenInclude(c => c.Exams)
            .Where(s => s.Enrollments.Any(e => e.Course.Title == "Algorithm" && e.Course.Exams.Any(e => e.Date.Month == DateTime.Today.Month
            && e.Date.Year == DateTime.Today.Year)))
            .Select(s => new { s.Name, s.Email });
        
        // Explicit loading
        foreach (var student in students)
        {
            _context.Entry(student).Collection(s => s.Enrollments)
                .Query().Where(e => e.Course.Title == "Algorithm")
                .Include(e => e.Course)
                .ThenInclude(c => c.Exams.Any(e => e.Date.Month == DateTime.Today.Month 
                                                   && e.Date.Year == DateTime.Today.Year))
                .Load();
        }
        
        students.Where(s => s.Enrollments.Any(e => e.Course.Exams.Any()))
            .Select(s => new { s.Name, s.Email });
        
        // 9. Select title and credit of courses, where students age less than 20 and exam max score is between 70 and 90
        // Eagle loading

        _context.Courses.Include(c => c.Exams).ThenInclude(e => e.ExamResult)
            .ThenInclude(er => er.Student).Where(c => c.Exams.Any(e => e.MaxScore > 70 && e.MaxScore < 90
                && e.ExamResult.Student.BirthDate.Year > DateTime.Today.Year - 20))
            .Select(c => new { c.Title, c.Credit });
        
        // Explicit loading

        foreach (var course in courses)
        {
            _context.Entry(course).Collection(c => c.Exams)
                .Query().Where(e => e.MaxScore > 70 && e.MaxScore < 90).Load();

            foreach (var exam in course.Exams)
            {
                _context.Entry(exam).Reference(e => e.ExamResult)
                    .Query().Where(er => er.Student.BirthDate.Year > DateTime.Today.Year - 20).Load();
            }
        }
        
        courses.Where(c => c.Exams.Any(e => e.ExamResult.Student != null))
            .Select(c => new { c.Title, c.Credit });
        // 10. Select name of instructors, whose exams max score is multiple of 20
        // Eager loading
        
        _context.Instructors.Include(i => i.CourseAssignments)
            .ThenInclude(ca => ca.Course).ThenInclude(c => c.Exams)
            .Where(i => i.CourseAssignments.Any(ca => ca.Course.Exams.Any(e => e.MaxScore % 20 == 0)))
            .Select(i => i.Name);
        
        // Explicit loading

        foreach (var instructor in instructors)
        {
            _context.Entry(instructor).Collection(i => i.CourseAssignments)
                .Query().Include(ca => ca.Course)
                .ThenInclude(c => c.Exams.Any(e => e.MaxScore % 20 == 0))
                .Load();
        }
        
        instructors.Where(i => i.CourseAssignments.Any(ca => ca.Course.Exams.Any()))
            .Select(i => i.Name);
        
        // 11. Select name and email of students, who had exams in "Algorithm" course
        // Eager loading
        _context.Students.Include(s => s.Enrollments)
            .ThenInclude(e => e.Course).ThenInclude(c => c.Exams)
            .Where(s => s.Enrollments.Any(e => e.Course.Title == "Algorithm" && e.Course.Exams.Count > 0))
            .Select(s => new { s.Name, s.Email });
        
        // Explicit loading

        foreach (var student in students)
        {
            _context.Entry(student).Collection(s => s.Enrollments)
                .Query().Where(e => e.Course.Title == "Algorithm").Load();

            foreach (var enrollment in student.Enrollments)
            {
                _context.Entry(enrollment).Reference(e => e.Course)
                    .Query().Where(c => c.Exams.Count > 0).Load();
            }
        }
        
        students.Where(s => s.Enrollments.Any(e => e.Course.Exams.Any()))
            .Select(s => new { s.Name, s.Email });
        
        // 12. Select name of students, who have more than 3 exams
        // Eager loading
        _context.Students.Include(s => s.ExamResults)
            .Where(s => s.ExamResults.Count > 3)
            .Select(s => new { s.Name, s.Email });
        
        // Explicit loading
        foreach (var student in students)
        {
            _context.Entry(student).Collection(s => s.ExamResults).Load();
        }
        
        students.Where(s => s.ExamResults.Count > 3)
            .Select(s => new { s.Name, s.Email });
        
        // 13. Select name of instructors with no assigned courses
        // Eager loading

        _context.Instructors.Include(i => i.CourseAssignments)
            .Where(i => i.CourseAssignments.Count == 0);
        
        // Explicit loading
        foreach (var instructor in instructors)
        {
            _context.Entry(instructor).Collection(i => i.CourseAssignments).Load();
        }
        
        instructors.Where(i => i.CourseAssignments.Count == 0)
            .Select(i => i.Name);
        
        // 14. Select name of instructors, who have at least 10 students in one course
        // Eager loading
        
        _context.Instructors.Include(i => i.CourseAssignments)
            .ThenInclude(ca => ca.Course).ThenInclude(c => c.Enrollments)
            .Where(i => i.CourseAssignments.Any(
                ca => ca.Course.Enrollments.Count >= 10))
            .Select(i => i.Name);
        
        // Explicit loading

        foreach (var instructor in instructors)
        {
            _context.Entry(instructor).Collection(i => i.CourseAssignments)
                .Query().Include(ca => ca.Course).ThenInclude(c => c.Enrollments)
                .Where(ca => ca.Course.Enrollments.Count >= 10).Load();
        }
        
        instructors.Where(i => i.CourseAssignments.Any(ca => ca.Course.Enrollments.Count >= 10))
            .Select(i => i.Name);
    }
}