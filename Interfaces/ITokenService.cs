using Farm.Models.Identity;

namespace Farm.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
