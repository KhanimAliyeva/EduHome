using EduHome.Models;
using EduHome.Models.Common;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Context
{
    public class ApDbContext: DbContext
    {
        public ApDbContext(DbContextOptions<ApDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<CourseImage> CourseImages { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseStudent> CourseStudents { get; set; }

    }
}
