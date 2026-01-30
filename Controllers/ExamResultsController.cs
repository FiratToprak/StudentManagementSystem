using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Models.ViewModels;

namespace StudentManagementSystem.Controllers
{
    public class ExamResultsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExamResultsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ExamResults
        public async Task<IActionResult> Index()
        {
            var examResults = await _context.ExamResults
                .Include(e => e.Student)
                .Include(e => e.Course)
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();

            return View(examResults);
        }

        // GET: ExamResults/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new ExamResultViewModel
            {
                Students = await _context.Students
                    .Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.FullName} ({s.Number})"
                    })
                    .ToListAsync(),
                Courses = await _context.Courses
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    })
                    .ToListAsync(),
                ExamDate = DateTime.Now
            };

            return View(viewModel);
        }

        // POST: ExamResults/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExamResultViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var examResult = new ExamResult
                {
                    StudentId = viewModel.StudentId,
                    CourseId = viewModel.CourseId,
                    Score = viewModel.Score,
                    ExamDate = viewModel.ExamDate
                };

                _context.Add(examResult);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Sınav sonucu başarıyla kaydedildi.";
                return RedirectToAction(nameof(Index));
            }

            // Repopulate dropdowns
            viewModel.Students = await _context.Students
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.FullName} ({s.Number})"
                })
                .ToListAsync();

            viewModel.Courses = await _context.Courses
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();

            return View(viewModel);
        }

        // GET: ExamResults/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var examResult = await _context.ExamResults.FindAsync(id);
            if (examResult == null)
            {
                return NotFound();
            }

            var viewModel = new ExamResultViewModel
            {
                Id = examResult.Id,
                StudentId = examResult.StudentId,
                CourseId = examResult.CourseId,
                Score = examResult.Score,
                ExamDate = examResult.ExamDate,
                Students = await _context.Students
                    .Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.FullName} ({s.Number})",
                        Selected = s.Id == examResult.StudentId
                    })
                    .ToListAsync(),
                Courses = await _context.Courses
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name,
                        Selected = c.Id == examResult.CourseId
                    })
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // POST: ExamResults/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExamResultViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var examResult = await _context.ExamResults.FindAsync(id);
                    if (examResult == null)
                    {
                        return NotFound();
                    }

                    examResult.StudentId = viewModel.StudentId;
                    examResult.CourseId = viewModel.CourseId;
                    examResult.Score = viewModel.Score;
                    examResult.ExamDate = viewModel.ExamDate;

                    _context.Update(examResult);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Sınav sonucu başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExamResultExists(viewModel.Id))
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

            // Repopulate dropdowns
            viewModel.Students = await _context.Students
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.FullName} ({s.Number})"
                })
                .ToListAsync();

            viewModel.Courses = await _context.Courses
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();

            return View(viewModel);
        }

        // GET: ExamResults/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var examResult = await _context.ExamResults
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (examResult == null)
            {
                return NotFound();
            }

            return View(examResult);
        }

        // POST: ExamResults/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var examResult = await _context.ExamResults.FindAsync(id);
            if (examResult != null)
            {
                _context.ExamResults.Remove(examResult);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Sınav sonucu başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: ExamResults/GetStudentCourseInfo
        public async Task<IActionResult> GetStudentCourseInfo(int studentId, int courseId)
        {
            var examCount = await _context.ExamResults
                .CountAsync(e => e.StudentId == studentId && e.CourseId == courseId);

            var average = await _context.ExamResults
                .Where(e => e.StudentId == studentId && e.CourseId == courseId)
                .Select(e => (decimal?)e.Score)
                .AverageAsync() ?? 0;

            var isCompleted = examCount >= 3;

            return Json(new
            {
                examCount,
                average = Math.Round(average, 2),
                isCompleted,
                message = isCompleted ? "Bu ders için öğrenci tamamlanmıştır (3 sınav)." : $"Bu dersten {examCount} sınav kaydı var."
            });
        }

        private bool ExamResultExists(int id)
        {
            return _context.ExamResults.Any(e => e.Id == id);
        }
    }
}
