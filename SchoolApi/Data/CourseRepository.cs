using System.Data;
using Microsoft.Data.SqlClient;
using SchoolApi.Models;

namespace SchoolApi.Data;

/// <summary>Pure ADO.NET data access: SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter.</summary>
public class CourseRepository : ICourseRepository
{
    private readonly string _cs;

    public CourseRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("SchoolDb")
              ?? throw new InvalidOperationException("Connection string 'SchoolDb' is missing.");
    }

    private static Course Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Title = r.GetString(1),
        Description = r.IsDBNull(2) ? null : r.GetString(2),
        Credits = r.GetInt32(3)
    };

    // Connected access: SqlDataReader (forward-only, read-only)
    public List<Course> GetAll()
    {
        var list = new List<Course>();
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand("SELECT Id, Title, Description, Credits FROM Courses ORDER BY Id", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    // Disconnected access: SqlDataAdapter + DataTable, parameterised to prevent SQL injection
    public List<Course> Search(string term)
    {
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            "SELECT Id, Title, Description, Credits FROM Courses WHERE Title LIKE @term ORDER BY Id", conn);
        cmd.Parameters.Add("@term", SqlDbType.NVarChar, 150).Value = "%" + term + "%";
        using var adapter = new SqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);

        return table.Rows.Cast<DataRow>().Select(row => new Course
        {
            Id = (int)row["Id"],
            Title = (string)row["Title"],
            Description = row["Description"] == DBNull.Value ? null : (string)row["Description"],
            Credits = (int)row["Credits"]
        }).ToList();
    }

    public Course? GetById(int id)
    {
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand("SELECT Id, Title, Description, Credits FROM Courses WHERE Id = @id", conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public int Add(Course c)
    {
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            "INSERT INTO Courses (Title, Description, Credits) OUTPUT INSERTED.Id VALUES (@t, @d, @c)", conn);
        cmd.Parameters.Add("@t", SqlDbType.NVarChar, 150).Value = c.Title;
        cmd.Parameters.Add("@d", SqlDbType.NVarChar, 500).Value = (object?)c.Description ?? DBNull.Value;
        cmd.Parameters.Add("@c", SqlDbType.Int).Value = c.Credits;
        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(Course c)
    {
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            "UPDATE Courses SET Title = @t, Description = @d, Credits = @c WHERE Id = @id", conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = c.Id;
        cmd.Parameters.Add("@t", SqlDbType.NVarChar, 150).Value = c.Title;
        cmd.Parameters.Add("@d", SqlDbType.NVarChar, 500).Value = (object?)c.Description ?? DBNull.Value;
        cmd.Parameters.Add("@c", SqlDbType.Int).Value = c.Credits;
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand("DELETE FROM Courses WHERE Id = @id", conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}
