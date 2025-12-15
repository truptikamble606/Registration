using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Registration.Models;

namespace Registration.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentsApiController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: api/StudentsApi
        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // GET: api/StudentsApi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        // POST: api/StudentsApi
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateStudent([FromForm] Student student)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Save photo
            if (student.Photo != null)
                student.PhotoPath = await SaveFileAsync(student.Photo, "photos");

            // Save PDF
            if (student.PdfFile != null)
                student.PDFPath = await SaveFileAsync(student.PdfFile, "pdfs");

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        // PUT: api/StudentsApi/5
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateStudent(int id, [FromForm] Student student)
        {
            if (id != student.Id) return BadRequest();

            var dbStudent = await _context.Students.FindAsync(id);
            if (dbStudent == null) return NotFound();

            // Update fields
            dbStudent.Name = student.Name;
            dbStudent.Email = student.Email;
            dbStudent.PhoneNo = student.PhoneNo;
            dbStudent.Gender = student.Gender;
            dbStudent.Course = student.Course;
            dbStudent.Address = student.Address;
            dbStudent.DateOfBirth = student.DateOfBirth;

            // Update photo
            if (student.Photo != null)
            {
                if (!string.IsNullOrEmpty(dbStudent.PhotoPath))
                {
                    string oldPhoto = Path.Combine(_webHostEnvironment.WebRootPath, "photos", dbStudent.PhotoPath);
                    if (System.IO.File.Exists(oldPhoto)) System.IO.File.Delete(oldPhoto);
                }
                dbStudent.PhotoPath = await SaveFileAsync(student.Photo, "photos");
            }

            // Update PDF
            if (student.PdfFile != null)
            {
                if (!string.IsNullOrEmpty(dbStudent.PDFPath))
                {
                    string oldPdf = Path.Combine(_webHostEnvironment.WebRootPath, "pdfs", dbStudent.PDFPath);
                    if (System.IO.File.Exists(oldPdf)) System.IO.File.Delete(oldPdf);
                }
                dbStudent.PDFPath = await SaveFileAsync(student.PdfFile, "pdfs");
            }

            _context.Students.Update(dbStudent);
            await _context.SaveChangesAsync();
            return Ok(dbStudent);
        }

        // DELETE: api/StudentsApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            // Delete files
            if (!string.IsNullOrEmpty(student.PhotoPath))
            {
                string photoPath = Path.Combine(_webHostEnvironment.WebRootPath, "photos", student.PhotoPath);
                if (System.IO.File.Exists(photoPath)) System.IO.File.Delete(photoPath);
            }

            if (!string.IsNullOrEmpty(student.PDFPath))
            {
                string pdfPath = Path.Combine(_webHostEnvironment.WebRootPath, "pdfs", student.PDFPath);
                if (System.IO.File.Exists(pdfPath)) System.IO.File.Delete(pdfPath);
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Student deleted successfully" });
        }

        // Helper method to save files
        private async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            string folder = Path.Combine(_webHostEnvironment.WebRootPath, folderName);
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }
    }
}
