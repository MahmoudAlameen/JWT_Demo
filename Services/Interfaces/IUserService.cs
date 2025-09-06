using JWT_Demo.DTOs;
using Microsoft.AspNetCore.Identity;

namespace JWT_Demo.Services.Interfaces
{
    public interface IUserService
    {
        Task<IdentityResult> AddUser(DTOAddUser model);
        Task<DTOUserDetails> GetUser(string email);
        Task<DTOJWToken> Login(DTOLogin loginData);




    }
}
