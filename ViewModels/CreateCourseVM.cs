using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EduHome.ViewModels
{
    public class CreateCourseVM
    {

        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        [Required]
        [Precision(10, 2)]
        public decimal Price { get; set; }
        [Required]
        public List<IFormFile> Images { get; set; } = [];
    }
}
