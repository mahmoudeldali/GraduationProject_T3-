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
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;
        public Task<IEnumerable<AppUser>> GetAllAsync(Role? role = null,
        string? search = null)
        => _repo.GetAllAsync(role, search);
        public Task<AppUser?> GetAsync(int id) => _repo.GetByIdAsync(id);
        public async Task<bool> CreateAsync(AppUser u)
        {
            if (await _repo.EmailExistsAsync(u.Email)) return false;
            await _repo.AddAsync(u); return true;
        }
        public async Task<bool> UpdateAsync(AppUser u)
        {
            if (await _repo.EmailExistsAsync(u.Email, u.Id)) return false;
            await _repo.UpdateAsync(u); return true;
        }
        public async Task<bool> DeleteAsync(int id)
        { await _repo.DeleteAsync(id); return true; }
    }
}
