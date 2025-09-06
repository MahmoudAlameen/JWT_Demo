using JWT_Demo.DTOs;
using JWT_Demo.Models;
using JWT_Demo.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWT_Demo.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> UserManager;
        public UserService(UserManager<ApplicationUser> userManager)
        {
            UserManager = userManager;
        }

        public async Task<IdentityResult> AddUser(DTOAddUser model)
        {
            ApplicationUser user = new ApplicationUser();
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            return await UserManager.CreateAsync(user, model.Password);
        }
        public async Task<DTOUserDetails> GetUser(string email)
        {
            var user = await UserManager.FindByEmailAsync(email);
            DTOUserDetails userModel = new DTOUserDetails();
            userModel.Email = user.Email;
            userModel.PhoneNumber = user.PhoneNumber;
            userModel.UserName = user.UserName;
            return userModel;
        }
        public async Task<DTOJWToken> Login(DTOLogin loginData)
        {
            var user = await UserManager.FindByNameAsync(loginData.UserName);
            var isPasswordValid = await UserManager.CheckPasswordAsync(user, loginData.Password);
            if (user != null && isPasswordValid)
            {
                /* creating jwt token for the logedin user */
                var roles = await UserManager.GetRolesAsync(user);
                var preparedToken = PrepareJWTToken(user, roles);
                // objec / class that contain function used to create/ write token using prepared  JwtSecurityToken
                var tokenHandler = new JwtSecurityTokenHandler();
                var createdJWTToken = tokenHandler.WriteToken(preparedToken);
                return new DTOJWToken
                {
                    Token = createdJWTToken,
                    ExpireDate = preparedToken.ValidTo
                };
                
            }
            return null; 
        }
        private JwtSecurityToken PrepareJWTToken(ApplicationUser user, IList<string> roles)
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier , user.Id),
                new Claim (ClaimTypes.Email, user.Email),
                new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            // key for signaturing token 
            var authSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("#23232%$^edfdsfREK3232323sseeewwHFGUJIGBY"));
            // credentials for signing token , create token signature 
            SigningCredentials credentials = new SigningCredentials(algorithm: SecurityAlgorithms.HmacSha256, key: authSecurityKey);
             // object that should be prepared for creating token
            JwtSecurityToken token = new JwtSecurityToken(
                issuer: "http://localhost:25963",
                audience: "http://localhost:4200",
                expires: DateTime.Now.AddHours(1),
                claims: claims,
                signingCredentials: credentials
                );
            return token;
        }
    }
}
