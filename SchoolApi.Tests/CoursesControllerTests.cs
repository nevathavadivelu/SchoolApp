using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Moq;
using SchoolApi.Controllers;
using SchoolApi.Data;
using SchoolApi.Models;
using Xunit;

namespace SchoolApi.Tests;

public class CoursesControllerTests
{
    private readonly Mock<ICourseRepository> _repo = new();
    private readonly CoursesController _sut;

    public CoursesControllerTests() => _sut = new CoursesController(_repo.Object);

    // SqlException has no public constructor, so create an uninitialised instance for tests.
    private static SqlException MakeSqlException() =>
        (SqlException)RuntimeHelpers.GetUninitializedObject(typeof(SqlException));

    private static Course Sample(int id = 1) => new() { Id = id, Title = "Math", Description = "d", Credits = 3 };

    // ---------- READ ----------
    [Fact]
    public void GetAll_ReturnsOk_WithAllCourses()
    {
        _repo.Setup(r => r.GetAll()).Returns(new List<Course> { Sample(1), Sample(2) });

        var result = _sut.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(2, Assert.IsAssignableFrom<List<Course>>(ok.Value).Count);
    }

    [Fact]
    public void GetAll_WithSearchTerm_UsesSearch()
    {
        _repo.Setup(r => r.Search("ma")).Returns(new List<Course> { Sample() });

        var result = _sut.GetAll("ma");

        Assert.IsType<OkObjectResult>(result);
        _repo.Verify(r => r.Search("ma"), Times.Once);
        _repo.Verify(r => r.GetAll(), Times.Never);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsOk()
    {
        _repo.Setup(r => r.GetById(1)).Returns(Sample());

        var ok = Assert.IsType<OkObjectResult>(_sut.GetById(1));
        Assert.Equal("Math", ((Course)ok.Value!).Title);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetById(99)).Returns((Course?)null);
        Assert.IsType<NotFoundResult>(_sut.GetById(99));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void GetById_InvalidId_ReturnsBadRequest_AndSkipsDatabase(int id)
    {
        Assert.IsType<BadRequestObjectResult>(_sut.GetById(id));
        _repo.Verify(r => r.GetById(It.IsAny<int>()), Times.Never);
    }

    // ---------- CREATE ----------
    [Fact]
    public void Create_ValidCourse_ReturnsCreated_WithNewId()
    {
        _repo.Setup(r => r.Add(It.IsAny<Course>())).Returns(42);

        var result = _sut.Create(new Course { Title = "Chem", Credits = 2 });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(42, ((Course)created.Value!).Id);
    }

    [Fact]
    public void Create_NullBody_ReturnsBadRequest()
    {
        Assert.IsType<BadRequestObjectResult>(_sut.Create(null));
        _repo.Verify(r => r.Add(It.IsAny<Course>()), Times.Never);
    }

    [Theory]
    [InlineData("", 3)]
    [InlineData("   ", 3)]
    [InlineData("Title", 0)]
    [InlineData("Title", -1)]
    public void Create_InvalidValues_ReturnsBadRequest(string title, int credits)
    {
        var result = _sut.Create(new Course { Title = title, Credits = credits });
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Create_DatabaseThrowsSqlException_Returns500()
    {
        _repo.Setup(r => r.Add(It.IsAny<Course>())).Throws(MakeSqlException());

        var result = _sut.Create(new Course { Title = "X", Credits = 1 });

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    // ---------- UPDATE ----------
    [Fact]
    public void Update_ExistingCourse_ReturnsNoContent()
    {
        _repo.Setup(r => r.Update(It.Is<Course>(c => c.Id == 5))).Returns(true);
        Assert.IsType<NoContentResult>(_sut.Update(5, Sample()));
    }

    [Fact]
    public void Update_MissingCourse_ReturnsNotFound()
    {
        _repo.Setup(r => r.Update(It.IsAny<Course>())).Returns(false);
        Assert.IsType<NotFoundResult>(_sut.Update(5, Sample()));
    }

    // ---------- DELETE ----------
    [Fact]
    public void Delete_ExistingCourse_ReturnsNoContent()
    {
        _repo.Setup(r => r.Delete(1)).Returns(true);
        Assert.IsType<NoContentResult>(_sut.Delete(1));
    }

    [Fact]
    public void Delete_MissingCourse_ReturnsNotFound()
    {
        _repo.Setup(r => r.Delete(1)).Returns(false);
        Assert.IsType<NotFoundResult>(_sut.Delete(1));
    }

    // ---------- EXCEPTION HANDLING ----------
    [Fact]
    public void GetAll_DatabaseThrowsSqlException_Returns500()
    {
        _repo.Setup(r => r.GetAll()).Throws(MakeSqlException());
        Assert.Equal(500, Assert.IsType<ObjectResult>(_sut.GetAll()).StatusCode);
    }

    [Fact]
    public void Delete_DatabaseThrowsSqlException_Returns500()
    {
        _repo.Setup(r => r.Delete(It.IsAny<int>())).Throws(MakeSqlException());
        Assert.Equal(500, Assert.IsType<ObjectResult>(_sut.Delete(1)).StatusCode);
    }

    // ---------- ROLE-BASED ACCESS ----------
    [Theory]
    [InlineData(nameof(CoursesController.Create))]
    [InlineData(nameof(CoursesController.Update))]
    [InlineData(nameof(CoursesController.Delete))]
    public void WriteActions_RequireTeacherRole(string method)
    {
        var attr = typeof(CoursesController).GetMethod(method)!.GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(attr);
        Assert.Equal("Teacher", attr!.Roles);
    }

    [Theory]
    [InlineData(nameof(CoursesController.GetAll))]
    [InlineData(nameof(CoursesController.GetById))]
    public void ReadActions_DoNotRestrictToTeacher(string method)
    {
        var attr = typeof(CoursesController).GetMethod(method)!.GetCustomAttribute<AuthorizeAttribute>();
        Assert.Null(attr);   // class-level [Authorize] only -> Students allowed
        Assert.NotNull(typeof(CoursesController).GetCustomAttribute<AuthorizeAttribute>());
    }
}
