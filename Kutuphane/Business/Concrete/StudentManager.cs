using Business.Abstract;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;
using Core.Security.Hashing;
using System.Transactions;

namespace Business.Concrete;

public class StudentManager : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly IUserRepository _userRepository;

    public StudentManager(IStudentRepository studentRepository, ILoanRepository loanRepository, IUserRepository userRepository)
    {
        _studentRepository = studentRepository;
        _loanRepository = loanRepository;
        _userRepository = userRepository;
    }

    public DataResult<List<Student>> GetAll()
    {
        var students = _studentRepository.GetAll();
        return new DataResult<List<Student>>(students, true, "Öğrenciler başarıyla listelendi.");
    }

    public DataResult<Student> GetById(int id)
    {
        var student = _studentRepository.GetById(id);
        if (student == null)
            return new DataResult<Student>(null, false, "Öğrenci bulunamadı.");

        return new DataResult<Student>(student, true, "Öğrenci bulundu.");
    }

    public Result Add(StudentCreateDto studentDto)
    {
        if (_userRepository.GetByEmail(studentDto.Email) != null)
            return new Result(false, "Bu e-posta zaten kayıtlı.");

        try
        {
            // İzolasyon seviyesini açıkça ReadCommitted olarak belirtiyoruz —
            // TransactionScope'un varsayılanı (Serializable) burada gereğinden
            // ağır, gereksiz kilitlenmelere yol açabilir.
            using (var transactionScope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }))
            {
                byte[] passwordHash, passwordSalt;
                HashingHelper.CreatePasswordHash(studentDto.Password, out passwordHash, out passwordSalt);

                var user = new User
                {
                    Email = studentDto.Email,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    Role = "Student"
                };

                _userRepository.Add(user);

                var student = new Student
                {
                    UserId = user.Id,
                    FirstName = studentDto.FirstName,
                    LastName = studentDto.LastName,
                    Email = studentDto.Email,
                    RegistrationDate = DateTime.Now
                };

                _studentRepository.Add(student);

                transactionScope.Complete();

                return new Result(true, $"{student.FirstName} {student.LastName} başarıyla kayıt oldu.");
            }
        }
        catch (Exception ex)
        {
            return new Result(false, $"Kayıt sırasında beklenmeyen bir hata oluştu: {ex.Message}");
        }
    }

    public Result Update(StudentUpdateDto studentDto)
    {
        var student = _studentRepository.GetById(studentDto.Id);
        if (student == null)
            return new Result(false, "Güncellenecek öğrenci bulunamadı.");

        if (string.IsNullOrEmpty(studentDto.FirstName) || string.IsNullOrEmpty(studentDto.LastName))
            return new Result(false, "İsim ve Soyisim zorunludur.");

       
        if (!string.IsNullOrEmpty(studentDto.Email) && student.Email != studentDto.Email)
        {
            var linkedUser = _userRepository.GetById(student.UserId);
            if (linkedUser != null)
            {
                var conflictingUser = _userRepository.GetByEmail(studentDto.Email);
                if (conflictingUser != null && conflictingUser.Id != linkedUser.Id)
                {
                    return new Result(false, "Bu e-posta başka bir kullanıcı tarafından kullanılıyor.");
                }

                linkedUser.Email = studentDto.Email;
                _userRepository.Update(linkedUser);
            }

            student.Email = studentDto.Email;
        }

        student.FirstName = studentDto.FirstName;
        student.LastName = studentDto.LastName;

        _studentRepository.Update(student);

        return new Result(true, $"{student.FirstName} {student.LastName} başarıyla güncellendi.");
    }

    public Result Delete(int id)
    {
        var student = _studentRepository.GetById(id);
        if (student == null)
            return new Result(false, "Silinecek öğrenci bulunamadı.");

        bool hasActiveLoan = _loanRepository.GetAll()
            .Any(l => l.StudentId == id && l.ReturnDate == null);

        if (hasActiveLoan)
            return new Result(false, "Bu öğrencinin iade etmediği kitap(lar) var, silinemez.");

        _studentRepository.Delete(student);

        return new Result(true, $"{student.FirstName} {student.LastName} başarıyla silindi.");
    }
}