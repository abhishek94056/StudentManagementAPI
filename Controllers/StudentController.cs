using Microsoft.AspNetCore.Mvc;                        
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{   //@RestController
    //@RequestMapping("/api/students")
    [ApiController]
    [Route("api/students")]         //HttpServlet(c)
    public class StudentController : ControllerBase           
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet] //ResponseEntity(I)
        public IActionResult GetAllStudents()                       
        {
            return Ok(_service.GetAllStudents());
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _service.GetStudentById(id);
            if (student == null)
                return NotFound("Student not found");

            return Ok(student);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            _service.AddStudent(student);
            return Ok("Student added successfully");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            _service.UpdateStudent(id, student);
            return Ok("Student updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            _service.DeleteStudent(id);
            return Ok("Student deleted successfully");
        }
    }
}
