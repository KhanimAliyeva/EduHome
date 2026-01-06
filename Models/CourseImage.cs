using System.ComponentModel.DataAnnotations;

namespace EduHome.Models.Common
{
    public class CourseImage : BaseEntity
    {
        public string? ImageName { get; set; }
        [Required]
        [MaxLength(512)]
        public string ImageUrl { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
