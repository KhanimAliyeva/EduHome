using EduHome.Context;
using EduHome.Helpers;
using EduHome.Models;
using EduHome.Models.Common;
using EduHome.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EduHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseController(ApDbContext _context, IWebHostEnvironment _environment) : Controller
    {
        public IActionResult Index()
        {
            var vms = _context.Courses.Select(x => new GetCourseVM()
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Price = x.Price,
            }).ToList();
            return View(vms);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateCourseVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            foreach (var image in vm.Images)
            {
                if (!image.CheckType("image"))
                {
                    ModelState.AddModelError("Images", "Image format is required!");
                    return View(vm);
                }

                if (!image.CheckSize(2))
                {
                    ModelState.AddModelError("Images", "Image size cannot be greater than 2 MB!");
                    return View(vm);
                }
            }

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img", "course");

            Course course = new Course()
            {
                Title = vm.Title,
                Description = vm.Description,
                Price = vm.Price,
                CourseImages = []
            };

            foreach (var image in vm.Images)
            {
                string imageUniqueName = image.SaveFile(folderPath);
                CourseImage courseImage = new CourseImage()
                {
                    ImageUrl = imageUniqueName,
                    Course = course
                };
                course.CourseImages.Add(courseImage);
            }


            _context.Courses.Add(course);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Update(int id)
        {
            var course = _context.Courses.Include(x => x.CourseImages).FirstOrDefault(x => x.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            UpdateCourseVM vm = new UpdateCourseVM()
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                ImageUrls = course.CourseImages.Select(x => x.ImageUrl).ToList(),
                ImageIds = course.CourseImages.Select(x => x.Id).ToList(),
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(UpdateCourseVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existCourse = _context.Courses.Include(x => x.CourseImages).FirstOrDefault(x => x.Id == vm.Id);

            if (existCourse is null)
            {
                return NotFound();
            }

            foreach (var image in vm.Images)
            {
                if (!image.CheckType("image"))
                {
                    ModelState.AddModelError("Images", "Image format is required!");
                    return View(vm);
                }

                if (!image.CheckSize(2))
                {
                    ModelState.AddModelError("Images", "Image size cannot be greater than 2 MB!");
                    return View(vm);
                }
            }

            existCourse.Title = vm.Title;
            existCourse.Description = vm.Description;
            existCourse.Price = vm.Price;

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img", "course");



            foreach (var courseImage in existCourse.CourseImages.ToList())
            {
                var isExistImage = vm.ImageIds.Any(x => x == courseImage.Id);

                if (isExistImage == false)
                {
                    existCourse.CourseImages.Remove(courseImage);

                    if (System.IO.File.Exists(Path.Combine(folderPath, courseImage.ImageUrl)))
                    {
                        System.IO.File.Delete(Path.Combine(folderPath, courseImage.ImageUrl));
                    }
                }
            }

            foreach (var image in vm.Images)
            {
                string imageUniqueName = image.SaveFile(folderPath);
                CourseImage productImage = new CourseImage()
                {
                    ImageUrl = imageUniqueName,
                    CourseId = existCourse.Id
                };
                existCourse.CourseImages.Add(productImage);
            }

            _context.Courses.Update(existCourse);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var course = _context.Courses.Include(x => x.CourseImages).FirstOrDefault(x => x.Id == id);

            if (course is null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img", "course");



            foreach (var courseImage in course.CourseImages)
            {
                if (System.IO.File.Exists(Path.Combine(folderPath, courseImage.ImageUrl)))
                {
                    System.IO.File.Delete(Path.Combine(folderPath, courseImage.ImageUrl));
                }
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detail(int id)
        {
            var course = _context.Courses.Select(x => new GetCourseVM()
            {
                Id = x.Id,
                Description = x.Description,
                Title = x.Title,
                Price = x.Price,
                ImageUrls = x.CourseImages.Select(x => x.ImageUrl).ToList(),
            }).FirstOrDefault(x => x.Id == id);

            if (course is null)
            {
                return NotFound();
            }

            return View(course);
        }


    }
}
