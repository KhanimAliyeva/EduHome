using EduHome.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace EduHome.Models
{
    public class Course : BaseEntity
    {
        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        [Required]
        public decimal Price { get; set; }

        public ICollection<CourseStudent> CourseStudents { get; set; } = [];
        public ICollection<CourseImage> CourseImages { get; set; } = [];

    }
}
