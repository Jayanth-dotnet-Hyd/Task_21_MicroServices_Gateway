using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using StudentService.Repository;

namespace StudentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly EnrollmentRepo _repo;
        private readonly RegistrationClient _Client;

        public StudentsController(EnrollmentRepo repo,IHttpClientFactory factory)
        {
            _repo = repo;
            _Client = new RegistrationClient(factory.CreateClient("RegistrationClient"));
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.enrollments);
        }
        [HttpPost()]
        public async Task<IActionResult> CreateEnrollment([FromBody] Enrollment enrollment)
        {
            
            var course = await _Client.GetCourseByIdAsync(enrollment.CourseId);

            if (course == null)
                return NotFound("Course not available.");

            
            int newId = _repo.enrollments.Any() ? _repo.enrollments.Max(e => e.Id) + 1 : 1;


            var enrollments = new Enrollment
            {
                Id = newId,
                StudentId = enrollment.StudentId,
                StudentName = enrollment.StudentName,
                CourseId = enrollment.CourseId,
                CourseTitle = course.Title
            };

            _repo.enrollments.Add(enrollment);

            return CreatedAtAction(nameof(Get), new { id = enrollment.Id }, enrollment);
        }
    }
}
