using EduPlatform.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.Interfaces.Repositories
{
    public interface IUserRoleRepository
    {
        Task AddAsync(UserRole userRole);

        Task<List<string>> GetRolesByUserIdAsync(int userId);
    }
}
