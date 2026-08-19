using AutoMapper;
using StudentAPI.DTOs;
using StudentAPI.Models;

namespace StudentAPI.Mapping
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<StudentDTO, Student>();
            CreateMap<Student, StudentDTO>();
        }
    }
}