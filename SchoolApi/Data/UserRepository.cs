using System.Data;
using Microsoft.Data.SqlClient;
using SchoolApi.Models;

namespace SchoolApi.Data;

public class UserRepository : IUserRepository
{
    private readonly string _cs;

    public UserRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("SchoolDb")
              ?? throw new InvalidOperationException("Connection string 'SchoolDb' is missing.");
    }

    public User? GetByEmail(string email)
    {
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            "SELECT Id, Name, DateOfBirth, Designation, Email, PasswordHash FROM Users WHERE Email = @e", conn);
        cmd.Parameters.Add("@e", SqlDbType.NVarChar, 200).Value = email;
        conn.Open();
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new User
        {
            Id = r.GetInt32(0), Name = r.GetString(1), DateOfBirth = r.GetDateTime(2),
            Designation = r.GetString(3), Email = r.GetString(4), PasswordHash = r.GetString(5)
        };
    }

    public int Add(User u)
    {
        using var conn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            @"INSERT INTO Users (Name, DateOfBirth, Designation, Email, PasswordHash)
              OUTPUT INSERTED.Id VALUES (@n, @dob, @des, @e, @p)", conn);
        cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = u.Name;
        cmd.Parameters.Add("@dob", SqlDbType.Date).Value = u.DateOfBirth;
        cmd.Parameters.Add("@des", SqlDbType.NVarChar, 10).Value = u.Designation;
        cmd.Parameters.Add("@e", SqlDbType.NVarChar, 200).Value = u.Email;
        cmd.Parameters.Add("@p", SqlDbType.NVarChar, 200).Value = u.PasswordHash;
        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }
}
