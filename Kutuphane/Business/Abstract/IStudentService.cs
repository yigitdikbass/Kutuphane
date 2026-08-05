using Core.DTOs;
using Core.Entities;
using Core.Results;
namespace Business.Abstract;

public interface IStudentService
{
    DataResult<List<Student>> GetAll();
    DataResult<Student> GetById(int id);
    Result Add(StudentCreateDto studentDto);
    Result Update(StudentUpdateDto studentDto);
    Result Delete(int id);
}