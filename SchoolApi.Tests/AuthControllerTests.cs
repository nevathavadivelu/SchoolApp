using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolApi.Controllers;
using SchoolApi.Data;
using SchoolApi.Models;
using SchoolApi.Services;
using Xunit;

namespace SchoolApi.Tests;

public class AuthControllerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly AuthController _sut;

    public AuthControllerTests() => _sut = new AuthController(_users.Object, _tokens.Object);

    private static RegisterRequest ValidReg() => new()
    {
        Name = "Asha", DateOfBirth = new DateTime(2000, 1, 1),
        Designation = "Student", Email = "asha@x.com", Password = "secret123"
    };

    [Fact]
    public void Register_NewUser_Returns201_AndStoresHashedPassword()
    {
        User? saved = null;
        _users.Setup(u => u.GetByEmail(It.IsAny<string>())).Returns((User?)null);
        _users.Setup(u => u.Add(It.IsAny<User>())).Callback<User>(u => saved = u).Returns(1);

        var result = _sut.Register(ValidReg());

        Assert.Equal(201, Assert.IsType<ObjectResult>(result).StatusCode);
        Assert.NotEqual("secret123", saved!.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("secret123", saved.PasswordHash));
    }

    [Fact]
    public void Register_DuplicateEmail_ReturnsConflict()
    {
        _users.Setup(u => u.GetByEmail(It.IsAny<string>())).Returns(new User());
        Assert.IsType<ConflictObjectResult>(_sut.Register(ValidReg()));
    }

    [Fact]
    public void Register_InvalidDesignation_ReturnsBadRequest()
    {
        var req = ValidReg(); req.Designation = "Admin";
        Assert.IsType<BadRequestObjectResult>(_sut.Register(req));
    }

    [Fact]
    public void Login_CorrectCredentials_ReturnsToken()
    {
        var user = new User { Id = 1, Name = "T", Designation = "Teacher", Email = "t@x.com",
                              PasswordHash = BCrypt.Net.BCrypt.HashPassword("pw1234") };
        _users.Setup(u => u.GetByEmail("t@x.com")).Returns(user);
        _tokens.Setup(t => t.CreateToken(user)).Returns("jwt-token");

        var result = _sut.Login(new LoginRequest { Email = "t@x.com", Password = "pw1234" });

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void Login_WrongPassword_ReturnsUnauthorized()
    {
        var user = new User { Email = "t@x.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("right") };
        _users.Setup(u => u.GetByEmail("t@x.com")).Returns(user);

        Assert.IsType<UnauthorizedObjectResult>(_sut.Login(new LoginRequest { Email = "t@x.com", Password = "wrong" }));
    }
}
