using Core.DTOs;
using Core.Entities;
using Core.Results;

namespace Business.Abstract;

public interface IAuthService
{
    DataResult<User> Login(UserForLoginDto userForLoginDto);
}