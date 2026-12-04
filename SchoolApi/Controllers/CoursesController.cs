using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolApi.Data;
using SchoolApi.Models;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]                                   // any logged-in user can read
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;
    public CoursesController(ICourseRepository repo) => _repo = repo;

    private static IActionResult DbError() => new ObjectResult(new { message = "Database error." }) { StatusCode = 500 };

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search = null)
    {
        try
        {
            var data = string.IsNullOrWhiteSpace(search) ? _repo.GetAll() : _repo.Search(search);
            return Ok(data);
        }
        catch (SqlException) { return DbError(); }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be positive." });
        try
        {
            var course = _repo.GetById(id);
            return course is null ? NotFound() : Ok(course);
        }
        catch (SqlException) { return DbError(); }
    }

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public IActionResult Create([FromBody] Course? course)
    {
        if (course is null || string.IsNullOrWhiteSpace(course.Title) || course.Credits <= 0)
            return BadRequest(new { message = "Title and positive credits are required." });
        try
        {
            course.Id = _repo.Add(course);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }
        catch (SqlException) { return DbError(); }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public IActionResult Update(int id, [FromBody] Course? course)
    {
        if (id <= 0 || course is null || string.IsNullOrWhiteSpace(course.Title) || course.Credits <= 0)
            return BadRequest(new { message = "Invalid course data." });
        try
        {
            course.Id = id;
            return _repo.Update(course) ? NoContent() : NotFound();
        }
        catch (SqlException) { return DbError(); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public IActionResult Delete(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be positive." });
        try
        {
            return _repo.Delete(id) ? NoContent() : NotFound();
        }
        catch (SqlException) { return DbError(); }
    }
}
