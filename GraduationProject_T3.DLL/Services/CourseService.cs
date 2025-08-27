using GraduationProject_T3.BLL.Services.Contracts;
using GraduationProject_T3.DAL.Entities;
using GraduationProject_T3.DAL.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GraduationProject_T3.BLL.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        public CourseService(ICourseRepository repo) => _repo = repo;
        public Task<IEnumerable<Course>> GetAllAsync(string? search = null)
        => _repo.GetAllAsync(search);
        public Task<Course?> GetAsync(int id) => _repo.GetByIdAsync(id);
        public async Task<bool> CreateAsync(Course course)
        {
            
            if (await _repo.NameExistsAsync(course.Name)) return false;
            await _repo.AddAsync(course);
            return true;
        }
        public async Task<bool> UpdateAsync(Course course)
        {
            if (await _repo.NameExistsAsync(course.Name, course.Id)) return
            false;
            await _repo.UpdateAsync(course);
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
            return true;
        }
    }
}
