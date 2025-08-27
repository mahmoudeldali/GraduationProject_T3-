using GraduationProject_T3.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject_T3.DAL.Repositories.Contracts
{
    public interface IGradeRepository
    {
        Task<IEnumerable<Grade>> GetBySessionAsync(int sessionId);
        Task<IEnumerable<Grade>> GetByTraineeAsync(int traineeId);
        Task<Grade?> GetByIdAsync(int id);
        Task AddAsync(Grade grade);
        Task UpdateAsync(Grade grade);
        Task DeleteAsync(int id);
    }
}
