using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers;

public class StudentsController : Controller
{
    private readonly ApplicationDbContext _dbb;

        public StudentsController(ApplicationDbContext db)
        {
            _dbb = db;
        }
        public async Task<IActionResult> Index(string? search, bool over18 = false)
        {
            IQueryable<Student> query = _dbb.Students.AsQueryable();

        
            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();
                query = query.Where(s =>
                    EF.Functions.Like(s.FirstName, $"%{term}%") ||
                    EF.Functions.Like(s.LastName, $"%{term}%"));
            }

    
            if (over18)
            {
                query = query.Where(s => s.Age > 18);
            }


            ViewBag.TotalCount = await _dbb.Students.CountAsync();
            ViewBag.FilteredCount = await query.CountAsync();

            var students = await query
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Over18 = over18;

            return View(students);
        }


        public async Task<IActionResult> Details(int id)
        {
            var student = await _dbb.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        
        public IActionResult Create() => View();

   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid) return View(student);

            _dbb.Students.Add(student);         
            await _dbb.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(int id)
        {
            var student = await _dbb.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return BadRequest();
            if (!ModelState.IsValid) return View(student);

            _dbb.Entry(student).State = EntityState.Modified;  
            await _dbb.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var student = await _dbb.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _dbb.Students.FindAsync(id);
            if (student != null)
            {
                _dbb.Students.Remove(student);   
                await _dbb.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
}