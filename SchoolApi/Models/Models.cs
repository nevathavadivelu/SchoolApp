using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models;

public class Course
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = "";
    [StringLength(500)] public string? Description { get; set; }
    [Range(1, 20)] public int Credits { get; set; }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Designation { get; set; } = "Student";   // Teacher | Student
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

public class RegisterRequest
{
    [Required] public string Name { get; set; } = "";
    [Required] public DateTime DateOfBirth { get; set; }
    [Required] public string Designation { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
}

public class LoginRequest
{
    [Required] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
