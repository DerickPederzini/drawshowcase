using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Users.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace DrawShowcaseAPI.Users {
    public class TokenService : ITokenService {

        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration configuration) {
            _config = configuration;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Secret"]!));
            Console.WriteLine(_config["JWT:Secret"]);
            Console.WriteLine(_config["JWT:Issuer"]);
            Console.WriteLine(_config["JWT:Secret"]);
        }

        public string createToken(Account account) {
            var claims = new List<Claim> {
                new (JwtRegisteredClaimNames.Email, account.Email),
                new (JwtRegisteredClaimNames.GivenName, account.UserName),
            };

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds,
                Issuer = _config["JWT:Issuer"],
                Audience = _config["JWT:Audience"],
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);

        }
    }
}
