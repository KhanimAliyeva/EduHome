using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EduHome.ViewModels
{
    public class UpdateCourseVM
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        [Required]
        [Precision(10, 2)]
        public decimal Price { get; set; }
        public List<IFormFile>? Images { get; set; } = [];
        public List<string>? ImageUrls { get; set; } = [];
        public List<int>? ImageIds { get; set; } = [];
    }
}
