using Business.Abstract;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using Core.Security.Hashing;
using DataAccess.Abstract;

namespace Business.Concrete;

public class AuthManager : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public DataResult<User> Login(UserForLoginDto dto)
    {
        var userToCheck = _userRepository.GetByEmail(dto.Email);
        if (userToCheck == null) return new DataResult<User>(null, false, "Kullanıcı bulunamadı.");

        if (!HashingHelper.VerifyPasswordHash(dto.Password, userToCheck.PasswordHash, userToCheck.PasswordSalt))
            return new DataResult<User>(null, false, "Şifre hatalı.");

        return new DataResult<User>(userToCheck, true, "Giriş başarılı.");
    }
}