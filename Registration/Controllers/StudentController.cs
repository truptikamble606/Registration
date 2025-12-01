using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Registration.Models;

namespace Registration.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Student
        public async Task<IActionResult> Index()
        {
            var list = await _context.Students.ToListAsync();
            return View(list);
        }

        // GET: Student/Create
        public IActionResult Create()
        {
            LoadCourses();
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                if (student.Photo != null)
                {
                    student.PhotoPath = await SavePhotoAsync(student.Photo);
                }

                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadCourses();
            return View(student);
        }

        // GET: Student/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            LoadCourses();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            var dbStudent = await _context.Students.FindAsync(id);
            if (dbStudent == null) return NotFound();

            if (ModelState.IsValid)
            {
                dbStudent.Name = student.Name;
                dbStudent.DateOfBirth = student.DateOfBirth;
                dbStudent.Email = student.Email;
                dbStudent.PhoneNo = student.PhoneNo;
                dbStudent.Gender = student.Gender;
                dbStudent.Course = student.Course;
                dbStudent.Address = student.Address;

                // Save Photo
                if (student.Photo != null)
                {
                    dbStudent.PhotoPath = await SavePhotoAsync(student.Photo);
                }

                _context.Students.Update(dbStudent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadCourses();
            return View(student);
        }

        private async Task<string?> SavePhotoAsync(object photo)
        {
            throw new NotImplementedException();
        }


        // GET: Student/Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // GET: Student/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Student/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

       
  
        private async Task<string> SavePhotoAsync(IFormFile photo)
        {
            string folder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName);
            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            return "/uploads/" + fileName;
        }

        public async Task<IActionResult> MapCourses(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.StudentCourseMappings)
                .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            var courses = await _context.Courses.ToListAsync();

            ViewBag.Student = student;
            ViewBag.Courses = courses;

            return PartialView("_CoursePopup");
        }
        [HttpPost]
        public async Task<IActionResult> ToggleCourse(int studentId, int courseId, bool isChecked)
        {
            if (isChecked)
            {
                if (!_context.StudentCourseMappings.Any(x => x.StudentId == studentId && x.CourseId == courseId))
                {
                    _context.StudentCourseMappings.Add(new StudentCourseMapping
                    {
                        StudentId = studentId,
                        CourseId = courseId
                    });
                }
            }
            else
            {
                var mapping = await _context.StudentCourseMappings
                    .FirstOrDefaultAsync(x => x.StudentId == studentId && x.CourseId == courseId);
                if (mapping != null)
                    _context.StudentCourseMappings.Remove(mapping);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }




        private void LoadCourses()
        {
            ViewBag.Courses = new List<string> { "C#", "Java", "Python", "ASP.NET", "JavaScript" };
        }
    }
}
