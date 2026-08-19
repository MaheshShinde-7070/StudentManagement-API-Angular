using StudentAPI.Models;
using StudentAPI.Repository;

namespace StudentAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository repository;

        public StudentService(IStudentRepository repository)
        {
            this.repository = repository;
        }

        public async Task<List<Student>> GetStudents()
        {
            return await repository.GetStudents();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await repository.GetStudentById(id);
        }

        public async Task AddStudent(Student student)
        {
            await repository.AddStudent(student);
        }

        public async Task UpdateStudent(Student student)
        {
            await repository.UpdateStudent(student);
        }

        public async Task DeleteStudent(int id)
        {
            await repository.DeleteStudent(id);
        }
    }
}