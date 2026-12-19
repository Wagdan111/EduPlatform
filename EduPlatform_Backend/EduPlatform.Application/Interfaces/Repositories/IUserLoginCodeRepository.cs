using EduPlatform.Domain.Enums;
using EduPlatform.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.Interfaces.Repositories
{
    public interface IUserLoginCodeRepository
    {
        Task AddAsync(UserLoginCode loginCode);

        Task<UserLoginCode?> GetLatestValidCodeAsync(
            int userId,
            enOtpPurpose purpose);

        Task InvalidatePreviousCodesAsync(
            int userId,
            enOtpPurpose purpose);

        Task UpdateAsync(UserLoginCode userLogin);

        Task<UserLoginCode?> GetLatestCodeAsync(int userId,
            enOtpPurpose purpose);
    }
}
