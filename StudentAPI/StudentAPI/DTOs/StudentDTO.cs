using System.ComponentModel.DataAnnotations;

namespace StudentAPI.DTOs
{
    public class StudentDTO
    {
        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Email { get; set; }

        public int? Age { get; set; }

        public string? Course { get; set; }
    }
}