using CourseService.Models;

namespace StudentService
{
    public class RegistrationClient
    {
        private readonly HttpClient _client;
        public RegistrationClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            try
            {
                
                var course = await _client.GetFromJsonAsync<Course>($"api/Courses/{id}");

                return course; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching course: {ex.Message}");
                return null;
            }
        }
    }

}
