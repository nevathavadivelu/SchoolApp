using SchoolApi.Models;

namespace SchoolApi.Data;

public interface ICourseRepository
{
    List<Course> GetAll();
    List<Course> Search(string term);
    Course? GetById(int id);
    int Add(Course course);          // returns new Id
    bool Update(Course course);      // false if no row matched
    bool Delete(int id);             // false if no row matched
}
