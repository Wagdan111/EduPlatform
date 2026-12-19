using EduPlatform.Application.Interfaces.Repositories;
using EduPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Infrastructure.Repositories
{
    public class UserRoleRepository  :IUserRoleRepository
    {
        private readonly EduPlatformDbContext _context;
        public UserRoleRepository(EduPlatformDbContext context) 
        {
            _context = context;
        }

        public async Task AddAsync(UserRole userRole)
        {
            _context.UserRoles.Add(userRole);///
            await _context.SaveChangesAsync();
        }

        public async Task<List<string>> GetRolesByUserIdAsync(int userId)
        {
            return  await _context.UserRoles
                .AsNoTracking()
                .Where(r => r.UserId == userId)
                .Select(r => r.Role.Name)
                .ToListAsync();
        }
    }
}
