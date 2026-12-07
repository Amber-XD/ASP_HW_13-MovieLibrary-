using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Bll.DTO;
using Bll.Models.Result;
using DLL.Repository;
using Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace Bll.Service
{
    public class IdentityAuthService
    {
        private readonly UserManager<User> _userManager;

        private readonly SignInManager<User> _signInManager;

        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly JwtTokenService _tokenService;
        private readonly IMapper _mapper;

        public IdentityAuthService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IMapper mapper,
            JwtTokenService jwtTokenService,
            IRefreshTokenRepository refreshTokenRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _tokenService = jwtTokenService;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<RegistrationResult> RegisterUserAsync(UserDto userDto, string password)
        {
            var configuration = _mapper.ConfigurationProvider;

            try
            {
                _mapper.ConfigurationProvider.AssertConfigurationIsValid();
            }
            catch (AutoMapperConfigurationException ex)
            {
                Console.WriteLine(ex.Message);

                if (ex.Errors != null)
                {
                    System.Diagnostics.Debug.WriteLine(ex.ToString());

                    foreach (var error in ex.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine(error.ToString());
                    }
                }

                throw;
            }

            var user = _mapper.Map<User>(userDto);
            user.Id = Guid.NewGuid().ToString();

            //Створення користувача в Identity
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User"); // Додавання ролі "User" після успішної реєстрації
                return new RegistrationResult
                {
                    Success = true,
                    UserId = user.Id,
                    Errors = Array.Empty<string>()
                };
            }
            else
            {
                return new RegistrationResult
                {
                    Success = false,
                    UserId = null,
                    Errors = result.Errors.Select(e => e.Description).ToArray()
                };
            }

        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByNameAsync(loginDto.Login);
            if (user == null)
            {
                return null;
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, true);
            if (!result.Succeeded)
            {
                return null;
            }

            return await CreateSessionAsync(user);
        }

        public async Task<bool> ValidateUserCredentialsAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByNameAsync(loginDto.Login);
            if (user == null)
            {
                return false;
            }
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            return result.Succeeded;
        }


        public async Task<UserDto?> GetUserByIdAsync(string userId)
        {
            //Пошук користувача за його ідентифікатором (userId) у базі даних за допомогою UserManager
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null;
            }
            return _mapper.Map<UserDto>(user);
        }


        private async Task<LoginResponseDto> CreateSessionAsync(User user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            // Считання ролі користувача з бази даних за допомогою UserManager. Метод GetRolesAsync повертає список ролей, до яких належить користувач. У цьому випадку ми отримуємо всі ролі користувача і зберігаємо їх у змінній roles.
            var roles = await _userManager.GetRolesAsync(user);
            // Створення JWT-токена за допомогою сервісу JwtTokenService. Метод CreateToken приймає об'єкт користувача та список його ролей і повертає об'єкт LoginResponceDto, який містить згенерований токен доступу (AccessToken) та час його дії (ExpiresAtUtc).
            var responce = _tokenService.CreateToken(user, roles.ToList(), userClaims);
            // Генерація нового refresh-токена за допомогою сервісу JwtTokenService. Метод GenerateRefreshToken створює випадковий рядок, який буде використовуватися як refresh-токен для оновлення доступу користувача без повторного входу.
            var refreshToken = _tokenService.GenerateRefreshToken();
            // Створення об'єкта RefreshToken, який містить хеш refresh-токена, ідентифікатор користувача та час дії refresh-токена. Хеш refresh-токена створюється за допомогою методу HashRefreshToken сервісу JwtTokenService, щоб забезпечити безпеку зберігання токена в базі даних.
            var session = new RefreshToken
            {
                TokenHash = _tokenService.HashRefreshToken(refreshToken),
                UserId = user.Id,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(int.Parse("7")), // Наприклад, 7 днів
                SecurityStamp = await _userManager.GetSecurityStampAsync(user)
            };

            await _refreshTokenRepository.AddAsync(session);

            responce.RefreshToken = refreshToken;
            responce.RefreshTokenExpiresAtUtc = session.ExpiresAtUtc;
            return responce;
        }

        public async Task<LoginResponseDto?> RefreshTokenAsync(string refreshToken)
        {

            var hashedToken = _tokenService.HashRefreshToken(refreshToken); // Отримання хешованого значення refresh-токена для пошуку в базі даних.

            var existingToken = await _refreshTokenRepository.GetByHashAsync(hashedToken); // Пошук існуючого refresh-токена в базі даних за його хешованим значенням. Якщо токен не знайдено або він недійсний (відкликаний або прострочений), метод повертає null.

            if (existingToken == null || existingToken.RevokeAtUtc != null || existingToken.ExpiresAtUtc <= DateTime.UtcNow)
            {
                return null; // Токен не знайдено або він недійсний
            }

            var user = await _userManager.FindByIdAsync(existingToken.UserId); // Пошук користувача, пов'язаного з існуючим refresh-токеном, за його унікальним ідентифікатором (UserId). Якщо користувача не знайдено, метод повертає null.

            if (user == null)
            {
                return null; // Користувача не знайдено
            }

            var stamp = await _userManager.GetSecurityStampAsync(user); // Отримання security stamp користувача за допомогою UserManager. Security stamp використовується для перевірки, чи змінився стан користувача (наприклад, зміна пароля або відкликання облікового запису). Якщо security stamp не збігається з тим, що збережено в базі даних, це означає, що стан користувача змінився, і refresh-токен стає недійсним.

            if (stamp != existingToken.SecurityStamp)
            {
                return null; // Security stamp не збігається
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return null; // Користувач заблокований
            }

            if (!await _signInManager.CanSignInAsync(user))
            {
                return null;
            }

            // Генерація нового refresh-токена
            var newRefreshToken = _tokenService.GenerateRefreshToken();
            var newHashedToken = _tokenService.HashRefreshToken(newRefreshToken);
            // Оновлення токена в базі даних
            var tokenRotated = await _refreshTokenRepository.RotateToken(hashedToken, newHashedToken);
            if (!tokenRotated)
            {
                return null; // Не вдалося оновити токен
            }

            // Створення нового JWT-токена
            var roles = await _userManager.GetRolesAsync(user);
            var userClaims = await _userManager.GetClaimsAsync(user);
            var responce = _tokenService.CreateToken(user, roles.ToList(), userClaims);
            responce.RefreshToken = newRefreshToken;
            responce.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(int.Parse("7")); // Наприклад, 7 днів
            return responce;
        }

        public async Task LogoutAsync(string token)
        {
            var hashedToken = _tokenService.HashRefreshToken(token); // Значення хешованого значення refresh-токена для пошуку в базі даних.
            await _refreshTokenRepository.RevokeAsync(hashedToken); // Виклик методу RevokeAsync з репозиторію для відкликання (revocation) існуючого refresh-токена. Це означає, що токен більше не буде дійсним і не може бути використаний для отримання нового JWT-токена.
        }
    }
}
