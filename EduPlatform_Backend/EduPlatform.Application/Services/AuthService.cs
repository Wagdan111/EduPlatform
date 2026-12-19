using EduPlatform.Application.DTOs.Auth;
using EduPlatform.Application.Interfaces.Repositories;
using EduPlatform.Application.Interfaces.Services;
using EduPlatform.Application.Settings;
using EduPlatform.Infrastructure;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EduPlatform.Domain.Enums;
using EduPlatform.Application.Exceptions;

namespace EduPlatform.Application.Services
{
    public class AuthService :IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly OtpSettings _otpSettings;
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly ITokenService _tokenService;
        private readonly IUserLoginCodeRepository _userLoginCode;

        public AuthService(IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork,
            IUserRoleRepository userRoleRepository,
            IOptions<OtpSettings> otpSettings,
            IOtpService otpService,
            IEmailService emailService,
            ITokenService tokenService,
            IUserLoginCodeRepository userLoginCode) 
        { 
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
            _userRoleRepository = userRoleRepository;
            _otpSettings = otpSettings.Value;
            _otpService = otpService;
            _emailService = emailService;
            _tokenService = tokenService;
            _userLoginCode = userLoginCode;
        }


        public async Task<SendCodeResponse> RegisterAsync(RegisterRequest dto)
        {

            string code = _otpService.GenerateCode();
            var now = DateTime.UtcNow;
            int userId = 0;

            // Check whether an unverified user already exists
            var user = await _userRepository.GetUnverifiedUserByEmailAsync(dto.Email);

            if (user != null)
            {
                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    // Invalidate previous verification codes
                    await CreateAndSaveOtpRecordAsync(user,
                      code,
                      enOtpPurpose.EmailVerification);

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();
                }
                catch
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw;
                }

                // Send verification email after committing the transaction
                return await SendOtpEmailAsync(dto.Email,
                 code,
                 enOtpPurpose.EmailVerification);
            }

            // Check whether the email is already registered and verified
            if (await _userRepository.ExistsByEmailAsync(dto.Email))
                throw new ConflictException("Email already exists.");

            // Get Student role
            var role = await _roleRepository.GetByNameAsync("Student");

            if (role == null)
                throw new NotFoundException("Student role was not found.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Create new user
                var newUser = new User
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    IsEmailVerified = false,
                    IsActive = true,
                    CreatedAt = now
                };

                await _userRepository.AddAsync(newUser);
                await _unitOfWork.SaveChangesAsync();

                // Get generated UserId
                userId = newUser.UserId;

                // Assign Student role
                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = role.RoleId,
                    AssignedAt = now
                };

                await _userRoleRepository.AddAsync(userRole);

                // Create verification code
                var newUserLogin = new UserLoginCode
                {
                    UserId = userId,
                    CodeHash = code,
                    ExpiresAt = now.AddMinutes(_otpSettings.ExpirationMinutes),
                    CreatedAt = now,
                    Purpose = enOtpPurpose.EmailVerification,
                    Attempts = 0
                };

                await _userLoginCode.AddAsync(newUserLogin);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            if (!await CheckResendCooldownAsync(
            userId,
            enOtpPurpose.EmailVerification))
            {
                throw new ConflictException(
                    "Please wait before requesting another code.");
            }

            return await SendOtpEmailAsync(dto.Email,
                 code,
                 enOtpPurpose.EmailVerification);
        }

        public async Task<AuthResponse> VerifyEmailAsync(VerifyEmailRequest dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                throw new NotFoundException("User is Not Found");


            if (user.IsEmailVerified)
                throw new ConflictException("Email is already verified.");

            var latestValidCode = await _userLoginCode.GetLatestValidCodeAsync(
                user.UserId, enOtpPurpose.EmailVerification);

            if (latestValidCode == null)
                throw new NotFoundException("There is no valid code.");

            await ValidateOtpCodeAsync(
                dto.Code,
                latestValidCode,
                enOtpPurpose.EmailVerification);


            var userRoles = await _userRoleRepository.GetRolesByUserIdAsync(user.UserId);
            if (!userRoles.Any())
                throw new NotFoundException("No roles found for this user.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                user.IsEmailVerified = true;
                user.LastLoginAt = DateTime.UtcNow;

                await _userRepository.UpdateAsync(user);


                latestValidCode.UsedAt = DateTime.UtcNow;

                await _userLoginCode.UpdateAsync(latestValidCode);


                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return CreateAuthResponse(user, userRoles);
        }

        public async Task<SendCodeResponse> ResendEmailVerificationCodeAsync(
            ResendCodeRequest dto)
        {

            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                throw new NotFoundException("User is Not Found");

            if (user.IsEmailVerified)
                throw new ConflictException("Email is already verified.");

            if (!await CheckResendCooldownAsync(
              user.UserId,
              enOtpPurpose.EmailVerification))
            {
                throw new ConflictException(
                    "Please wait before requesting another code.");
            }

            string code = _otpService.GenerateCode();

            await _unitOfWork.BeginTransactionAsync();

            try
            {

                await CreateAndSaveOtpRecordAsync(user,
                    code,
                    enOtpPurpose.EmailVerification);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return await SendOtpEmailAsync(dto.Email,
                  code,
                  enOtpPurpose.EmailVerification);
        }

        public async Task<SendCodeResponse> LoginAsync(LoginRequest dto)
        {

            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if(user == null)
                throw new NotFoundException("User is Not Found");

            if (!user.IsActive)
                throw new ForbiddenException("Your account is inactive.");

            if (!user.IsEmailVerified)
                throw new ForbiddenException("Email is not verified.");

            if (!await CheckResendCooldownAsync(
                 user.UserId,
                 enOtpPurpose.Login))
            {
                throw new ConflictException(
                    "Please wait before requesting another code.");
            }

            string code = _otpService.GenerateCode();

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await CreateAndSaveOtpRecordAsync(user,
                    code,
                    enOtpPurpose.Login);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return await SendOtpEmailAsync(dto.Email,
                            code,
                            enOtpPurpose.Login);
        }

        public async Task<SendCodeResponse> ResendLoginCodeAsync(
            ResendCodeRequest dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                throw new NotFoundException("User is Not Found");

            if (!user.IsEmailVerified)
                throw new ForbiddenException("Email is not verified.");

            if (!user.IsActive)
                throw new ForbiddenException("Your account is inactive.");

            if (!await CheckResendCooldownAsync(
              user.UserId,
              enOtpPurpose.Login))
            {
                throw new ConflictException(
                    "Please wait before requesting another code.");
            }

            string code = _otpService.GenerateCode();
            
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await CreateAndSaveOtpRecordAsync(user, 
                    code,
                    enOtpPurpose.Login);


                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return await SendOtpEmailAsync(dto.Email,
                code, 
                enOtpPurpose.Login);
        }

        public async Task<AuthResponse> VerifyLoginCodeAsync(VerifyLoginCodeRequest dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                throw new NotFoundException("User is Not Found");


            if (!user.IsEmailVerified)
                throw new ForbiddenException("Email is not verified.");

            var latestValidCode = await _userLoginCode.GetLatestValidCodeAsync(
                user.UserId, enOtpPurpose.Login);

            if (latestValidCode == null)
                throw new NotFoundException("There is no valid code.");

            await ValidateOtpCodeAsync(
                dto.Code,
                latestValidCode,
                enOtpPurpose.Login);


            var userRoles = await _userRoleRepository.GetRolesByUserIdAsync(user.UserId);
            if (!userRoles.Any())
                throw new NotFoundException("No roles found for this user.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                user.LastLoginAt = DateTime.UtcNow;

                await _userRepository.UpdateAsync(user);


                latestValidCode.UsedAt = DateTime.UtcNow;

                await _userLoginCode.UpdateAsync(latestValidCode);


                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }



            return CreateAuthResponse(user, userRoles);
        }

        private async Task CreateAndSaveOtpRecordAsync(User user,
            string code,
            enOtpPurpose purpose)
        {
            var now = DateTime.UtcNow;
            var newUserLogin = new UserLoginCode
            {
                UserId = user.UserId,
                CodeHash = code,
                ExpiresAt = now.AddMinutes(_otpSettings.ExpirationMinutes),
                CreatedAt = now,
                Purpose = purpose,
                Attempts = 0
            };

            await _userLoginCode.InvalidatePreviousCodesAsync(
                   user.UserId,
                   purpose);

            await _userLoginCode.AddAsync(newUserLogin);
        }

        private async Task ValidateOtpCodeAsync(
          string code,
          UserLoginCode? latestValidCode,
          enOtpPurpose purpose)
        {
            if (latestValidCode == null)
                throw new NotFoundException("There is no valid code.");

            if (latestValidCode.Attempts >= _otpSettings.MaxAttempts)
            {
                await _userLoginCode.InvalidatePreviousCodesAsync(
                    latestValidCode.UserId, purpose);

                throw new ForbiddenException(
                    "You have reached the allowed number of attempts.");
            }

            if (code != latestValidCode.CodeHash)
            {
                latestValidCode.Attempts++;

                await _unitOfWork.SaveChangesAsync();

                if (latestValidCode.Attempts >= _otpSettings.MaxAttempts)
                {
                    await _userLoginCode.InvalidatePreviousCodesAsync(
                        latestValidCode.UserId, purpose);

                    throw new ForbiddenException(
                        "You have reached the allowed number of attempts.");
                }

                throw new ConflictException("The code is not correct.");
            }
        }

        private AuthResponse CreateAuthResponse(User user, List<string> userRoles)
        {
            TokenUserData userData = new TokenUserData
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Roles = userRoles
            };

            var tokenResult = _tokenService.GenerateAccessToken(userData);

            return new AuthResponse
            {
                FullName = user.FullName,
                Email = user.Email,
                AccessToken = tokenResult.AccessToken,
                Roles = userRoles,
                ExpiresAt = tokenResult.ExpiresAt,
                UserId = user.UserId,

            };
        }

        private async Task<bool> CheckResendCooldownAsync(
          int userId,
          enOtpPurpose purpose)
        {
            var lastCode = await _userLoginCode.GetLatestCodeAsync(
                userId, purpose);

            if (lastCode == null)
                return true;

            DateTime resendAvailableAt = lastCode.CreatedAt
                .AddSeconds(_otpSettings.ResendCooldownSeconds);

            return DateTime.UtcNow >= resendAvailableAt;
        }

        private async Task<SendCodeResponse> SendOtpEmailAsync(
          string email,
          string code,
          enOtpPurpose purpose)
        {
            string subject;
            string body;

            if (purpose == enOtpPurpose.EmailVerification)
            {
                subject = $"{code} is your sign up code";
                body = $"Verification code {code}";
            }
            else
            {
                subject = $"{code} is your login code";
                body = $"Login code {code}";
            }

            await _emailService.SendEmailAsync(email, subject, body);

            return new SendCodeResponse
            {
                Message = "Verification code has been sent to your email.",
                ResendAvailableInSeconds = _otpSettings.ResendCooldownSeconds,
                ExpiresInSeconds = _otpSettings.ExpirationMinutes * 60
            };
        }
    }
}
