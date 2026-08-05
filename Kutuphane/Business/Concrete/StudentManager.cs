using Business.Abstract;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;
using Core.Security.Hashing; // HashingHelper için doğru namespace'i eklediğinden emin ol
using System.Transactions;   // TransactionScope için gerekli kütüphane

namespace Business.Concrete;

public class StudentManager : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly IUserRepository _userRepository; // 👈 readonly eklendi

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
        // 1. E-posta kontrolü
        if (_userRepository.GetByEmail(studentDto.Email) != null)
            return new Result(false, "Bu e-posta zaten kayıtlı.");

        // Transaction başlatıyoruz. Bu blok içindeki tüm işlemler ya hep beraber başarılı olur ya da iptal edilir.
        try
        {
            using (var transactionScope = new TransactionScope())
            {
                // 2. Şifreyi hashle
                byte[] passwordHash, passwordSalt;
                HashingHelper.CreatePasswordHash(studentDto.Password, out passwordHash, out passwordSalt);

                // 3. User tablosuna kaydet
                var user = new User
                {
                    Email = studentDto.Email,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    Role = "Student" // 🛡️ Öğrenci yetkisi
                };

                _userRepository.Add(user);
                // Not: Repository içindeki Add metodu çalışıp SaveChanges tetiklendiğinde User.Id otomatik dolacaktır.

                // 4. Student tablosuna User ID ile birlikte kaydet
                var student = new Student
                {
                    UserId = user.Id, // 👈 İlişki kuruldu
                    FirstName = studentDto.FirstName,
                    LastName = studentDto.LastName,
                    Email = studentDto.Email,
                    RegistrationDate = DateTime.Now
                };

                _studentRepository.Add(student);

                // 5. İşlemlerde hiçbir hata çıkmadıysa işlemi onayla (Commit)
                transactionScope.Complete();

                return new Result(true, $"{student.FirstName} {student.LastName} başarıyla kayıt oldu.");
            }
        }
        catch (Exception ex)
        {
            // Eğer blok içinde herhangi bir yerde hata fırlatılırsa catch bloğuna düşeriz.
            // transactionScope.Complete() çalışmadığı için, atılan User kaydı otomatik olarak geri alınır (Rollback).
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

        student.FirstName = studentDto.FirstName;
        student.LastName = studentDto.LastName;
        student.Email = studentDto.Email;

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