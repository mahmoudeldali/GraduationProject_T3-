using GraduationProject_T3.DAL.Data;
using GraduationProject_T3.DAL.Entities;
using GraduationProject_T3.DAL.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GraduationProject_T3.DAL.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _ctx;
        public UserRepository(AppDbContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<AppUser>> GetAllAsync(Role? role = null,
        string? search = null)
        {
            var q = _ctx.Users.AsQueryable();
            if (role.HasValue) q = q.Where(u => u.Role == role);
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(u => u.Name.Contains(search) ||
                u.Email.Contains(search));
            return await q.OrderBy(u => u.Name).ToListAsync();
        }
        public Task<AppUser?> GetByIdAsync(int id) =>
        _ctx.Users.FirstOrDefaultAsync(u => u.Id == id);
        public async Task AddAsync(AppUser user)
        {
            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync();
        }
        public async Task UpdateAsync(AppUser user)
        {
            _ctx.Users.Update(user);
            await _ctx.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _ctx.Users.FindAsync(id);
            if (entity is null) return;
            _ctx.Users.Remove(entity);
            await _ctx.SaveChangesAsync();
        }
        public Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            var q = _ctx.Users.AsQueryable();
            if (excludeId.HasValue)
                q = q.Where(u => u.Id != excludeId.Value);
            return q.AnyAsync(u => u.Email == email);
        }
    }
}
