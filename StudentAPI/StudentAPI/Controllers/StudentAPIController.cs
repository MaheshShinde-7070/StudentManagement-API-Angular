using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.DTOs;
using StudentAPI.Models;
using StudentAPI.Services;


namespace ASPCoreWebAPICRUD.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        private readonly IStudentService service;
        private readonly IMapper mapper;

        public StudentAPIController(IStudentService service, IMapper mapper)
        {
            this.service = service;
            this.mapper = mapper;
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            var data = await service.GetStudents();
            return Ok(data);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var student = await service.GetStudentById(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST
        [HttpPost]
        public async Task<ActionResult> AddStudent(StudentDTO dto)
        {
            Student student = mapper.Map<Student>(dto);

            student.CreatedDate = DateTime.Now;

            await service.AddStudent(student);

            return Ok("Student Added Successfully");
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentDTO dto)
        {
            var student = await service.GetStudentById(id);

            if (student == null)
                return NotFound("Student not found");

            mapper.Map(dto, student);

            await service.UpdateStudent(student);

            return Ok("Student Updated Successfully");
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await service.DeleteStudent(id);

            return Ok("Student Deleted Successfully");
        }
      
    }
}