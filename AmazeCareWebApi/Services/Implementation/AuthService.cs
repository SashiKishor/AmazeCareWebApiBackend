using AmazeCareWebApi.Dtos.User;
using AmazeCareWebApi.Exceptions.UserException;
using AmazeCareWebApi.Migrations;
using AmazeCareWebApi.Models;
using AmazeCareWebApi.Repository.Interface;
using AmazeCareWebApi.Services.Interface;

namespace AmazeCareWebApi.Services.Implementation
{
    public class AuthService:IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IJwtTokenService _jwtTokenService;
        public AuthService(IAuthRepository authRepository, IJwtTokenService jwtTokenService)
        {
            _authRepository = authRepository;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<(bool Sucess,string Message)> CreateUserAsync(UserCreateDto user)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
            var data=new User {
                UserName=user.UserName,
                FullName=user.FullName,
                Email=user.Email,
                PasswordHash= hashedPassword
            };
            await _authRepository.CreateUserAsync(data);
            return (true, "Sucessfully created.");
        }

        public async Task<(bool Sucess, string Message)> CreateUsers(AdminAccessCreateDto user)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
            var data = new User
            {
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                PasswordHash = hashedPassword,
                Role=user.Role
            };
            await _authRepository.CreateUserAsync(data);
            return (true, "Sucessfully created.");
        }

        public async Task<(bool Success, string Message, LoginResponceDto? Data)> LoginAsync(LoginRequestDto loginRequestDto)
        {
            try
            {
                var user = await _authRepository.GetUserByUserNameAsync(loginRequestDto.UserName);
                if (user == null)
                {
                    throw new UserNotFoundException("Username not found.");
                }
                if (!user.IsActive)
                {
                    throw new UserNotActiveException("User account is inactive");
                }
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginRequestDto.Password, user.PasswordHash);

                if (!isPasswordValid)
                {
                    throw new InvalidPasswordException("Invalid username and password");
                }

                string token = _jwtTokenService.GenerateToken(user, out DateTime expiresAt);
                var response = new LoginResponceDto
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    UserName = user.UserName,
                    Role = user.Role,
                    Token = token,
                    TokenExpiresAt = expiresAt
                };
                return (true, "Login Succesful", response);
            }
            catch (UserNotFoundException ex)
            {
                return (false, ex.Message, null);
            }
            catch (UserNotActiveException ex)
            {
                return (false, ex.Message, null);
            }
            catch (InvalidPasswordException ex)
            {
                return (false, ex.Message, null);
            }

        }

    }
}
