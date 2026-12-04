using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolApi.Data;
using SchoolApi.Models;
using SchoolApi.Services;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private static readonly string[] Roles = { "Teacher", "Student" };
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;

    public AuthController(IUserRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest? req)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Email)
            || string.IsNullOrEmpty(req.Password) || req.Password.Length < 6)
            return BadRequest(new { message = "Name, email and a password of at least 6 characters are required." });

        if (!Roles.Contains(req.Designation))
            return BadRequest(new { message = "Designation must be Teacher or Student." });

        try
        {
            if (_users.GetByEmail(req.Email) is not null)
                return Conflict(new { message = "Email already registered." });

            _users.Add(new User
            {
                Name = req.Name.Trim(),
                DateOfBirth = req.DateOfBirth,
                Designation = req.Designation,
                Email = req.Email.Trim().ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
            });
            return StatusCode(201, new { message = "Registered successfully." });
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new { message = "DB: " + ex.Message });
        }
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest? req)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrEmpty(req.Password))
            return BadRequest(new { message = "Email and password are required." });

        try
        {
            var user = _users.GetByEmail(req.Email.Trim().ToLowerInvariant());
            if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(new { token = _tokens.CreateToken(user), name = user.Name, role = user.Designation });
        }
        catch (SqlException)
        {
            return StatusCode(500, new { message = "Database error." });
        }
    }
}
