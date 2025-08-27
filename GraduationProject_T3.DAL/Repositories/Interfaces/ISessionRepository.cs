using GraduationProject_T3.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject_T3.DAL.Repositories.Contracts
{
    public interface ISessionRepository
    {
        Task<IEnumerable<Session>> GetByCourseAsync(int courseId);
        Task<Session?> GetByIdAsync(int id);
        Task AddAsync(Session session);
        Task UpdateAsync(Session session);
        Task DeleteAsync(int id);
    }
}
