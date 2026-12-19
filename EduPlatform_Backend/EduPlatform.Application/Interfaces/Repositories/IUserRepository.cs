using EduPlatform.Application.ReadModel.Users;
using EduPlatform.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<UserAuthInfo?> GetAuthInfoByEmailAsync(string email);

        Task<UserAuthInfo?> GetAuthInfoByIdAsync(int userId);

        Task<bool> ExistsByEmailAsync(string email);

        Task<User?> GetUnverifiedUserByEmailAsync(string email);

        Task AddAsync(User user);

        Task UpdateAsync(User user);
    }
}
