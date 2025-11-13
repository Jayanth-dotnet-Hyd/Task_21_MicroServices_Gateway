using StudentService.Models;

namespace StudentService.Repository
{
    public class EnrollmentRepo
    {
        public readonly List<Enrollment> enrollments = new()
    {
        new Enrollment
        {
            Id = 1,
            StudentId = 101,
            StudentName = "Jai",
            CourseId = 2,
            CourseTitle = "Cloud Computing"
        }
    };
    }
}
