using EduPlatform.Application.Interfaces.Repositories;
using EduPlatform.Domain.Enums;
using EduPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Infrastructure.Repositories
{
    public class UserLoginCodeRepository : IUserLoginCodeRepository
    {
        private readonly EduPlatformDbContext _context;

        public UserLoginCodeRepository(EduPlatformDbContext context) 
        {
            _context = context;
        }

        public Task AddAsync(UserLoginCode loginCode)
        {
           _context.UserLoginCodes.Add(loginCode);
            return Task.CompletedTask;
        }

        public async Task<UserLoginCode?> GetLatestValidCodeAsync(
            int userId,
            enOtpPurpose purpose)
        {
            return await _context.UserLoginCodes
                  .Where(
                     u => u.UserId == userId &&
                     u.Purpose == purpose &&
                     u.UsedAt == null &&
                     u.ExpiresAt > DateTime.UtcNow
                  )
                  .OrderByDescending(u => u.CreatedAt)
                  .FirstOrDefaultAsync();
        }

        public async Task<UserLoginCode?> GetLatestCodeAsync(int userId,
            enOtpPurpose purpose)
        {
            return await _context.UserLoginCodes
                 .Where(
                    u => u.UserId == userId &&
                    u.Purpose == purpose  
                 )
                 .OrderByDescending(u => u.CreatedAt)
                 .FirstOrDefaultAsync();
        }

        public async Task InvalidatePreviousCodesAsync(
            int userId,
            enOtpPurpose purpose)
        {
            await _context.UserLoginCodes
                .Where(
                   u => u.UserId == userId &&
                   u.Purpose == purpose &&
                   u.UsedAt == null &&
                   u.RevokedAt == null
                )
                .ExecuteUpdateAsync(setters => 
                   setters.SetProperty
                   (
                    u => u.RevokedAt,
                    DateTime.UtcNow
                   )
               );
        }

        public Task UpdateAsync(UserLoginCode userLogin)
        {
            if (userLogin == null) return Task.CompletedTask;

            userLogin.CodeHash = userLogin.CodeHash;
            userLogin.ExpiresAt = userLogin.ExpiresAt;
            userLogin.UsedAt = userLogin.UsedAt;
            userLogin.RevokedAt = userLogin.RevokedAt;
            userLogin.CreatedAt  = userLogin.CreatedAt;
            userLogin.Attempts = userLogin.Attempts;

            return Task.CompletedTask;
        }

        
    }
}
