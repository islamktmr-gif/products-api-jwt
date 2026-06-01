using AutoMapper;
using Business.Abstract;
using Core.Hashing;
using Core.JWT;
using Data_Access.Abstract;
using Entities;
using Entities.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class AuthenticationService :BaseService, IAuthenticationService
    {
        private readonly IRepository<User, int> _repository;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IRepository<User, int> repository, IMapper mapper, ITokenService tokenService) : base(mapper)
        {
            _repository = repository;
            _tokenService = tokenService;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest loginRequest)
        {
            var result= await _repository.GetByConditionAsync(u => u.Username == loginRequest.Username,y=>y.Roles);
            var user= result.FirstOrDefault();
            if (user is not null)
            {
                bool IsValidPassword = HashHelper.VerifyPasswordHash(loginRequest.Password, user.Password, user.PasswordSalt);
                if (IsValidPassword) {

                    var acceessToken = _tokenService.CreateToken(user, user.Roles);
                    var userDto = ObjectMapper.Map<User, UserDto>(user);
                    return new LoginResponse
                    {
                        Token = acceessToken.Token,
                        Expiration = acceessToken.Expiration,
                        User = userDto
                    };
                }
            }
            return null;
        }

        public async Task<LoginResponse> RegisterAsync(RegisterRequest registerRequest)
        {
            var user=ObjectMapper.Map<RegisterRequest, User>(registerRequest);
            user.Password=HashHelper.CreatePasswordHash(user.Password, out string passwordSalt);
            user.PasswordSalt = passwordSalt;
          
            user.Roles=new List<Role>() { new Role() { Name = "User" } };
            await _repository.AddAsync(user);


            var acceessToken = _tokenService.CreateToken(user, user.Roles);
            var userDto = ObjectMapper.Map<User, UserDto>(user);
            return new LoginResponse
            {
                Token = acceessToken.Token,
                Expiration = acceessToken.Expiration,
                User = userDto
            };
        }
    }
}
