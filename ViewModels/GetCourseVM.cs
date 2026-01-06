namespace EduHome.ViewModels
{
    public class GetCourseVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public List<string> ImageUrls { get; set; } = [];

    }
}
