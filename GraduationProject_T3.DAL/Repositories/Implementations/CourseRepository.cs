using GraduationProject_T3.DAL.Data;
using GraduationProject_T3.DAL.Entities;
using GraduationProject_T3.DAL.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GraduationProject_T3.DAL.Repositories.Implementations
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _ctx;
        public CourseRepository(AppDbContext ctx) => _ctx = ctx;


        public async Task<IEnumerable<Course>> GetAllAsync(string? search = null)
        {
            var q = _ctx.Courses.Include(c => c.Instructor).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(c => c.Name.Contains(search) || c.Category.Contains(search));
            return await q.OrderBy(c => c.Name).ToListAsync();
        }


        public Task<Course?> GetByIdAsync(int id) => _ctx.Courses
        .Include(c => c.Instructor)
        .FirstOrDefaultAsync(c => c.Id == id);


        public async Task AddAsync(Course course)
        {
            _ctx.Courses.Add(course);
            await _ctx.SaveChangesAsync();
        }


        public async Task UpdateAsync(Course course)
        {
            _ctx.Courses.Update(course);
            await _ctx.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var entity = await _ctx.Courses.FindAsync(id);
            if (entity is null) return;
            _ctx.Courses.Remove(entity);
            await _ctx.SaveChangesAsync();
        }


        public Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            var q = _ctx.Courses.AsQueryable();
            if (excludeId.HasValue)
                q = q.Where(c => c.Id != excludeId.Value);
            return q.AnyAsync(c => c.Name == name);
        }
    }
}
