
namespace McQueenMotors.Application.Interfaces;

public interface ITokenService
{
    string CreateToken(
        string userId,
        string name,
        string email,
        string role,
        string securityStamp,
        bool mustChangePassword);
}
