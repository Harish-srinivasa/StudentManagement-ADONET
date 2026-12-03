using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using ADO.DTOs;
using ADO.Models;
using ADO.Repositories;
using ADO.Services;

namespace ADO.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly TokenService _tokenService;

        public AuthController(
            IUserRepository userRepository,
            TokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            try
            {
                if (_userRepository.GetByEmail(dto.Email) != null)
                {
                    return BadRequest(new
                    {
                        message = "Email already registered"
                    });
                }

                var user = new User
                {
                    Name = dto.Name,
                    DateOfBirth = dto.DateOfBirth!.Value,
                    Designation = dto.Designation,
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                        dto.Password)
                };

                bool result = _userRepository.Register(user);

                if (!result)
                {
                    return BadRequest(new
                    {
                        message = "Registration failed: Repository returned false"
                    });
                }

                return Ok(new
                {
                    message = "Registration successful"
                });
            }
            catch (SqlException ex)
                when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email already registered"
                });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    message = "SQL Error: " + ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Registration Error: " + ex.Message
                });
            }
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            try
            {
                var user = _userRepository.GetByEmail(dto.Email);

                if (user == null ||
                    !BCrypt.Net.BCrypt.Verify(
                        dto.Password, user.PasswordHash))
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password"
                    });
                }

                string token = _tokenService.GenerateToken(user);

                return Ok(new
                {
                    message = "Login successful",
                    token = token,
                    userId = user.UserId,
                    name = user.Name,
                    email = user.Email,
                    role = user.Designation
                });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    message = "SQL Error: " + ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Login Error: " + ex.Message
                });
            }
        }
    }
}