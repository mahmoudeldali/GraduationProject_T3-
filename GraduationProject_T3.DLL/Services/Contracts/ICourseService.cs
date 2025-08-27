using GraduationProject_T3.DAL.Entities;

namespace GraduationProject_T3.BLL.Services.Contracts
{
    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetAllAsync(string? search = null);
        Task<Course?> GetAsync(int id);
        Task<bool> CreateAsync(Course course);
        Task<bool> UpdateAsync(Course course);
        Task<bool> DeleteAsync(int id);
    }
}
