using SmartHR.Models;

namespace SmartHR.Services;

public interface IJwtTokenService
{
    string CreateToken(Administrateur admin);
}