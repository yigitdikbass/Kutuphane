using Core.Entities;

public interface ITokenHelper
{
    string CreateToken(User user);
}