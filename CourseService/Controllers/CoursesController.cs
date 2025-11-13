using CourseService.Models;
using CourseService.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly CourseRepository _courseRepository;
        public CoursesController(CourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        [HttpGet]
        public IActionResult GetAllCourses()
        {
            return Ok(_courseRepository.courses);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var course = _courseRepository.courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound("Course Id Not Found");
            }
            return Ok(course);
        }
    }
}
