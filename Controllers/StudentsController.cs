using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Models.ViewModels;

namespace StudentManagementSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index(string searchString)
        {
            var students = from s in _context.Students
                           select s;

            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s =>
                    s.FullName.Contains(searchString) ||
                    s.Number.Contains(searchString) ||
                    s.Email.Contains(searchString) ||
                    s.GsmNumber.Contains(searchString));
            }

            var studentList = await students.ToListAsync();
            var viewModelList = new List<StudentListViewModel>();

            foreach (var student in studentList)
            {
                var examResults = await _context.ExamResults
                    .Where(e => e.StudentId == student.Id)
                    .ToListAsync();

                var courseGroups = examResults
                    .GroupBy(e => e.CourseId)
                    .Select(g => new
                    {
                        CourseId = g.Key,
                        ExamCount = g.Count(),
                        Average = g.Average(e => e.Score)
                    })
                    .Where(c => c.ExamCount >= 3)
                    .ToList();

                viewModelList.Add(new StudentListViewModel
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    Number = student.Number,
                    Email = student.Email,
                    GsmNumber = student.GsmNumber,
                    CompletedCoursesCount = courseGroups.Count,
                    OverallAverage = courseGroups.Any() ? courseGroups.Average(c => c.Average) : 0
                });
            }

            ViewData["SearchString"] = searchString;
            return View(viewModelList);
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            // Get course averages for this student
            var examResults = await _context.ExamResults
                .Where(e => e.StudentId == id)
                .Include(e => e.Course)
                .ToListAsync();

            var courseAverages = examResults
                .GroupBy(e => new { e.CourseId, e.Course.Name })
                .Select(g => new StudentCourseAverageViewModel
                {
                    CourseId = g.Key.CourseId,
                    CourseName = g.Key.Name,
                    AverageScore = Math.Round(g.Average(e => e.Score), 2),
                    ExamCount = g.Count(),
                    IsCompleted = g.Count() >= 3
                })
                .ToList();

            ViewBag.CourseAverages = courseAverages;
            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,Number,Email,GsmNumber")] Student student)
        {
            if (ModelState.IsValid)
            {
                // Check for unique constraints
                if (await _context.Students.AnyAsync(s => s.Number == student.Number))
                {
                    ModelState.AddModelError("Number", "Bu öğrenci numarası zaten kullanılıyor.");
                    return View(student);
                }

                if (await _context.Students.AnyAsync(s => s.Email == student.Email))
                {
                    ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanılıyor.");
                    return View(student);
                }

                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Number,Email,GsmNumber")] Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check for unique constraints (excluding current student)
                    if (await _context.Students.AnyAsync(s => s.Number == student.Number && s.Id != student.Id))
                    {
                        ModelState.AddModelError("Number", "Bu öğrenci numarası zaten kullanılıyor.");
                        return View(student);
                    }

                    if (await _context.Students.AnyAsync(s => s.Email == student.Email && s.Id != student.Id))
                    {
                        ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanılıyor.");
                        return View(student);
                    }

                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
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

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
