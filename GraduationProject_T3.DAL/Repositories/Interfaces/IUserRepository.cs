using GraduationProject_T3.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject_T3.DAL.Repositories.Contracts
{
    public interface IUserRepository
    {
        Task<IEnumerable<AppUser>> GetAllAsync(Role? role = null, string? search = null);
        Task<AppUser?> GetByIdAsync(int id);
        Task AddAsync(AppUser user);
        Task UpdateAsync(AppUser user);
        Task DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    }
}
