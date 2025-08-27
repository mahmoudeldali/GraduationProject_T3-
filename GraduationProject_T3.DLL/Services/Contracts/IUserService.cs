using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GraduationProject_T3.DAL.Entities;

namespace GraduationProject_T3.BLL.Services.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<AppUser>> GetAllAsync(Role? role = null, string? search = null);
        Task<AppUser?> GetAsync(int id);
        Task<bool> CreateAsync(AppUser u);
        Task<bool> UpdateAsync(AppUser u);
        Task<bool> DeleteAsync(int id);
    }
}
