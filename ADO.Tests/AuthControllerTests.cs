using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ADO.Controllers;
using ADO.Repositories;
using ADO.Services;
using ADO.Models;
using ADO.DTOs;

namespace ADO.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<IUserRepository> _repository;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _repository = new Mock<IUserRepository>();

            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Key"] =
                    "StudentManagementTestKey12345678901234567890",
                ["Jwt:Issuer"] = "StudentManagementAPI",
                ["Jwt:Audience"] = "StudentManagementClient",
                ["Jwt:ExpiryInMinutes"] = "60"
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            var tokenService = new TokenService(configuration);

            _controller = new AuthController(
                _repository.Object,
                tokenService
            );
        }

        // TEST 1: Successful registration
        [Fact]
        public void Register_ValidUser_ReturnsOk()
        {
            var dto = new RegisterDto
            {
                Name = "Test Teacher",
                DateOfBirth = new DateTime(1995, 5, 10),
                Designation = "Teacher",
                Email = "teacher@example.com",
                Password = "Teacher@123"
            };

            _repository
                .Setup(r => r.GetByEmail(dto.Email))
                .Returns((User?)null);

            _repository
                .Setup(r => r.Register(It.IsAny<User>()))
                .Returns(true);

            var result = _controller.Register(dto);

            Assert.IsType<OkObjectResult>(result);

            _repository.Verify(
           r => r.Register(It.Is<User>(u =>
               u.Email == dto.Email &&
               u.PasswordHash != dto.Password)),
           Times.Once
       );

            var registeredUser = (User)_repository.Invocations
                .Single(i => i.Method.Name == "Register")
                .Arguments[0];

            Assert.True(
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    registeredUser.PasswordHash
                )
            );
        }

        // TEST 2: Duplicate email registration
        [Fact]
        public void Register_DuplicateEmail_ReturnsBadRequest()
        {
            var dto = new RegisterDto
            {
                Email = "teacher@example.com"
            };

            _repository
                .Setup(r => r.GetByEmail(dto.Email))
                .Returns(new User
                {
                    Email = dto.Email
                });

            var result = _controller.Register(dto);

            Assert.IsType<BadRequestObjectResult>(result);

            _repository.Verify(
                r => r.Register(It.IsAny<User>()),
                Times.Never
            );
        }

        // TEST 3: Invalid login credentials
        [Fact]
        public void Login_InvalidCredentials_ReturnsUnauthorized()
        {
            var dto = new LoginDto
            {
                Email = "teacher@example.com",
                Password = "WrongPassword"
            };

            _repository
                .Setup(r => r.GetByEmail(dto.Email))
                .Returns(new User
                {
                    Email = dto.Email,
                    PasswordHash =
                        BCrypt.Net.BCrypt.HashPassword("Teacher@123")
                });

            var result = _controller.Login(dto);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }
    }
}