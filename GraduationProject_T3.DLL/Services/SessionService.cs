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
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _repo;
        public SessionService(ISessionRepository repo) => _repo = repo;
        public Task<IEnumerable<Session>> GetByCourseAsync(int courseId)
        => _repo.GetByCourseAsync(courseId);
        public Task<Session?> GetAsync(int id) => _repo.GetByIdAsync(id);
        public async Task<bool> CreateAsync(Session s)
        {
            if (s.StartDate.Date < DateTime.Today) return false;
            if (s.EndDate <= s.StartDate) return false;
            await _repo.AddAsync(s); return true;
        }
        public async Task<bool> UpdateAsync(Session s)
        {
            if (s.StartDate.Date < DateTime.Today) return false;
            if (s.EndDate <= s.StartDate) return false;
            await _repo.UpdateAsync(s); return true;
        }
        public async Task<bool> DeleteAsync(int id)
        { await _repo.DeleteAsync(id); return true; }
    }
}
