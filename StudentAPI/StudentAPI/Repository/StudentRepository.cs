using Microsoft.EntityFrameworkCore;
using StudentAPI.Models;

namespace StudentAPI.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly StudentDbContext context;

        public StudentRepository(StudentDbContext context)
        {
            this.context = context;
        }

        // GET ALL
        public async Task<List<Student>> GetStudents()
        {
            return await context.Students.ToListAsync();
        }

        // GET BY ID
        public async Task<Student?> GetStudentById(int id)
        {
            return await context.Students.FindAsync(id);
        }

        // ADD
        public async Task AddStudent(Student student)
        {
            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();
        }

        // UPDATE
        public async Task UpdateStudent(Student student)
        {
            context.Students.Update(student);
            await context.SaveChangesAsync();
        }

        // DELETE
        public async Task DeleteStudent(int id)
        {
            var data = await context.Students.FindAsync(id);

            if (data != null)
            {
                context.Students.Remove(data);
                await context.SaveChangesAsync();
            }
        }
    }
}