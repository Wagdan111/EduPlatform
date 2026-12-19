using EduPlatform.Application.Interfaces.Repositories;
using EduPlatform.Application.ReadModel.Users;
using EduPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Infrastructure.Repositories
{
    public class UserRepository :IUserRepository
    {
        private readonly EduPlatformDbContext _context;

        public UserRepository(EduPlatformDbContext context) 
        {
            _context = context;
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            return _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<UserAuthInfo?> GetAuthInfoByEmailAsync(string email)
        {
            return await _context.Users
                 .Where(u => u.Email == email)
                  .Select(u => new UserAuthInfo
                  {
                      UserId = u.UserId,
                      FullName = u.FullName,
                      Email = u.Email,
                      IsEmailVerified = u.IsEmailVerified,
                      IsActive = u.IsActive
                  })
                 .FirstOrDefaultAsync();
        }

        public async Task<UserAuthInfo?> GetAuthInfoByIdAsync(int userId)
        {
            return await _context.Users
                 .Where(u => u.UserId == userId)
                 .Select(u => new UserAuthInfo
                 {
                     UserId = u.UserId,
                     FullName = u.FullName,
                     Email = u.Email,
                     IsEmailVerified = u.IsEmailVerified,
                     IsActive = u.IsActive
                 })
                 .FirstOrDefaultAsync();
        }

        public Task<bool> ExistsByEmailAsync(string email)
        {
            return _context.Users.AnyAsync(u=>u.Email == email);
        }

        public Task<User?> GetUnverifiedUserByEmailAsync(string email)
        {
            return _context.Users.FirstOrDefaultAsync(u=>u.Email == email 
                   && u.IsEmailVerified ==  false);
        }

        public Task AddAsync(User user)
        {
            _context.Users.Add(user);

            return Task.CompletedTask;
        }

        public Task UpdateAsync(User user)
        {
            if (user == null) return Task.CompletedTask;

            user.FullName = user.FullName;
            user.Email = user.Email;
            user.IsEmailVerified = user.IsEmailVerified;
            user.IsActive = user.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            user.LastLoginAt = user.LastLoginAt;

             return Task.CompletedTask;
        }
    }
}
