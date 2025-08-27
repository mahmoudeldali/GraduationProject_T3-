using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GraduationProject_T3.DAL.Entities;

namespace GraduationProject_T3.BLL.Services.Contracts
{
    public interface ISessionService
    {
        Task<IEnumerable<Session>> GetByCourseAsync(int courseId);
        Task<Session?> GetAsync(int id);
        Task<bool> CreateAsync(Session s);
        Task<bool> UpdateAsync(Session s);
        Task<bool> DeleteAsync(int id);
    }
}
