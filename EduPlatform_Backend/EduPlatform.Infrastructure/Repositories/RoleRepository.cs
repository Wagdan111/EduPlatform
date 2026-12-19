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
    public class RoleRepository : IRoleRepository
    {
        private readonly EduPlatformDbContext _context;
        public RoleRepository(EduPlatformDbContext context) 
        {
            _context = context;
        }

        public Task<Role?> GetByNameAsync(string roleName)
        {
            return _context.Roles.FirstOrDefaultAsync(r=>r.Name == roleName);
        }

        public async Task<bool> ExistsByNameAsync(string roleName)
        {
           return await _context.Roles.AnyAsync(r => r.Name == roleName);
        }
    }
}
