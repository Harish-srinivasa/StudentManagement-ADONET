using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using ADO.Controllers;
using ADO.Repositories;
using ADO.Models;
using ADO.DTOs;

namespace ADO.Tests
{
    public class StudentsControllerTests
    {
        private readonly Mock<IStudentRepository> _repository;
        private readonly StudentsController _controller;

        public StudentsControllerTests()
        {
            _repository = new Mock<IStudentRepository>();

            _controller = new StudentsController(
                _repository.Object
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Role, "Teacher")
            };

            var identity = new ClaimsIdentity(
                claims, "TestAuthentication"
            );

            _controller.ControllerContext =
                new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(identity)
                    }
                };
        }

        // TEST 4: Retrieve student records
        [Fact]
        public void GetAll_ReturnsStudentList()
        {
            var students = new List<Student>
            {
                new Student
                {
                    StudentId = 1,
                    Name = "Test Student",
                    Email = "student@example.com",
                    Department = "CSE",
                    YearOfStudy = 2
                }
            };

            _repository
                .Setup(r => r.GetAll())
                .Returns(students);

            var result = _controller.GetAll();

            var response = Assert.IsType<OkObjectResult>(result);

            var data = Assert.IsType<List<Student>>(
                response.Value
            );

            Assert.Single(data);
            Assert.Equal("Test Student", data[0].Name);
        }

        // TEST 5: Create a student
        [Fact]
        public void Create_ValidStudent_ReturnsOk()
        {
            var dto = new StudentDto
            {
                Name = "New Student",
                DateOfBirth = new DateTime(2005, 5, 12),
                Email = "newstudent@example.com",
                Department = "CSE",
                YearOfStudy = 2
            };

            _repository
                .Setup(r => r.Create(It.IsAny<Student>()))
                .Returns(true);

            var result = _controller.Create(dto);

            Assert.IsType<OkObjectResult>(result);

            _repository.Verify(
                r => r.Create(It.Is<Student>(s =>
                    s.Name == dto.Name &&
                    s.CreatedBy == 1)),
                Times.Once
            );
        }

        // TEST 6: Update a student
        [Fact]
        public void Update_ExistingStudent_ReturnsOk()
        {
            var dto = new StudentDto
            {
                Name = "Updated Student",
                DateOfBirth = new DateTime(2005, 5, 12),
                Email = "student@example.com",
                Department = "IT",
                YearOfStudy = 3
            };

            _repository
                .Setup(r => r.Update(It.IsAny<Student>()))
                .Returns(true);

            var result = _controller.Update(1, dto);

            Assert.IsType<OkObjectResult>(result);

            _repository.Verify(
                r => r.Update(It.Is<Student>(s =>
                    s.StudentId == 1 &&
                    s.Name == dto.Name)),
                Times.Once
            );
        }

        // TEST 7: Delete a student
        [Fact]
        public void Delete_ExistingStudent_ReturnsOk()
        {
            _repository
                .Setup(r => r.Delete(1))
                .Returns(true);

            var result = _controller.Delete(1);

            Assert.IsType<OkObjectResult>(result);

            _repository.Verify(
                r => r.Delete(1),
                Times.Once
            );
        }
    }
}