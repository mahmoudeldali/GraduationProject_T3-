using GraduationProject_T3.DAL.Data;
using GraduationProject_T3.DAL.Entities;
using GraduationProject_T3.DAL.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace GraduationProject_T3.DAL.Repositories.Implementations
{
    public class SessionRepository : ISessionRepository
    {
        private readonly AppDbContext _ctx;
        public SessionRepository(AppDbContext ctx) => _ctx = ctx;


        public async Task<IEnumerable<Session>> GetByCourseAsync(int courseId)
        => await _ctx.Sessions.Where(s => s.CourseId == courseId)
        .OrderBy(s => s.StartDate)
        .ToListAsync();


        public Task<Session?> GetByIdAsync(int id) => _ctx.Sessions
        .Include(s => s.Course)
        .FirstOrDefaultAsync(s => s.Id == id);


        public async Task AddAsync(Session session)
        {
            _ctx.Sessions.Add(session);
            await _ctx.SaveChangesAsync();
        }


        public async Task UpdateAsync(Session session)
        {
            _ctx.Sessions.Update(session);
            await _ctx.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var entity = await _ctx.Sessions.FindAsync(id);
            if (entity is null) return;
            _ctx.Sessions.Remove(entity);
            await _ctx.SaveChangesAsync();
        }
    }
}
