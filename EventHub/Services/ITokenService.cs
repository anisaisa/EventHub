using EventHub.DTOs;
using EventHub.Models;


namespace EventHub.Services
{
    public interface ITokenService
    {
        AuthResponseDTO CreateToken(
            ApplicationUser user,
            IList<string> roles
            );
    }
}
