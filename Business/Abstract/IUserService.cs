using Entities;
using Entities.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(int id);
        Task<UserDto> UpdateAsync(UserDto user);
        Task DeleteAsync(int id);
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto> AddAsync(UserDto user);
    }
}
