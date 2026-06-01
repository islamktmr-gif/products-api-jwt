using AutoMapper;
using Business.Abstract;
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
    public class UserService : BaseService, IUserService
    {
        private readonly IRepository<User,int> _repository;

        public UserService(IRepository<User, int> repository, IMapper mapper):base(mapper)
        {
            _repository = repository;
        }

        public async Task<UserDto> AddAsync(UserDto user)
        {
            var dbitem = ObjectMapper.Map<UserDto, User>(user);
            var result = await _repository.AddAsync(dbitem);
            return ObjectMapper.Map<User, UserDto>(result);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var result = await _repository.GetAllAsync();
            return ObjectMapper.Map<List<User>, List<UserDto>>(result);
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var result= await _repository.GetByConditionAsync(u => u.Id == id);
            return ObjectMapper.Map<User,UserDto>(result.FirstOrDefault());
        }

        public async Task<UserDto> UpdateAsync(UserDto user)
        {
            var dbitem = ObjectMapper.Map<UserDto, User>(user);
            var result = await _repository.UpdateAsync(dbitem);
            return ObjectMapper.Map<User, UserDto>(result);
        }
    }
}
