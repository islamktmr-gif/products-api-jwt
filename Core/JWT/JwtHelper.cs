using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Core.JWT
{
    public interface ITokenService
    {
        AccessToken CreateToken(User user, List<Role> claims);
    }
    public class TokenService : ITokenService
    {
        private readonly TokenOptions tokenOptions;

        public TokenService(IConfiguration configuration)
        {
            tokenOptions = configuration.GetSection("JwtSetting").Get<TokenOptions>();
        }

        public AccessToken CreateToken(User user, List<Role> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: tokenOptions.Issuer,
                audience: tokenOptions.Audience,
                claims: GetClaims(user, claims),
                expires: DateTime.Now.AddMinutes(tokenOptions.Expiration),
                signingCredentials: creds
            );
           var jwttoken= new JwtSecurityTokenHandler().WriteToken(token);
            return new AccessToken
            {
                Token = jwttoken,
                Expiration = tokenOptions.Expiration
            };
        }

        private List<Claim> GetClaims(User user, List<Role> roles)
        {
            var claimList = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };
            claimList.AddRange(roles.Select(c => new Claim(ClaimTypes.Role, c.Name)));
            return claimList;
        }
    }
}
