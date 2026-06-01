using Entities;
using Entities.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IRolService
    {
        Task<RoleDto> GetRoleByIdAsync(int id);
        Task<RoleDto> UpdateAsync(RoleDto role);
        Task DeleteAsync(int id);
        Task<List<RoleDto>> GetAllAsync();
        Task<RoleDto> AddAsync(RoleDto role);
    }
}
