using AutoMapper;
using Bll.DTO;
using Bll.Service;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts;

namespace UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController(IdentityAuthService _identityAuthService, IMapper mapper) : ControllerBase
    {
        [HttpGet("{GetUser}")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = User.FindFirst("sub")?.Value; // Отримання унікального ідентифікатора користувача з токена

            var user = await _identityAuthService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<UserResponse>(user));
        }

        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<ActionResult<LoginResponseDto>> RefreshToken([FromBody] RefreshTokenRequest data, [FromServices] IValidator<RefreshTokenRequest> validator)
        {
            var validationResult = validator.Validate(data);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var loginResponse = await _identityAuthService.RefreshTokenAsync(data.RefreshToken);
            if (loginResponse == null)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token." });
            }
            return Ok(loginResponse);
        }


    }
}
