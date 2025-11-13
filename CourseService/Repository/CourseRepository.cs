using CourseService.Models;

namespace CourseService.Repository
{
    public class CourseRepository
    {
        public readonly List<Course> courses = new()
        {
            new() { Id = 1, Title = "Microservices Architecture", Instructor = "Dr. Allen", Credits = 4 },
            new() { Id = 2, Title = "Cloud Computing", Instructor = "Prof. Smith", Credits = 3 },
            new() { Id = 3, Title = "Data Structures", Instructor = "Dr. Lee", Credits = 4 }
        };
    }
}
