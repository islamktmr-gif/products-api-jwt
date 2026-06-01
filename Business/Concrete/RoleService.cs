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
    public class RoleService :BaseService, IRolService
    {
        private readonly IRepository<Role, int> _repository;

        public RoleService(IRepository<Role, int> repository, IMapper mapper):base(mapper)
        {
            _repository = repository;
        }

        public async Task<RoleDto> AddAsync(RoleDto role)
        {
            var dbitem= ObjectMapper.Map<RoleDto, Role>(role);
            var result = await _repository.AddAsync(dbitem);
            return ObjectMapper.Map<Role, RoleDto>(result);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var result = await _repository.GetAllAsync();
            return ObjectMapper.Map<List<Role>, List<RoleDto>>(result);
        }

        public async Task<RoleDto> GetRoleByIdAsync(int id)
        {
            var result = await _repository.GetByConditionAsync(r => r.Id == id);
            return ObjectMapper.Map<Role, RoleDto>(result.FirstOrDefault());
        }

        public async Task<RoleDto> UpdateAsync(RoleDto role)
        {
            var dbitem = ObjectMapper.Map<RoleDto, Role>(role);
            var result = await _repository.UpdateAsync(dbitem);
            return ObjectMapper.Map<Role, RoleDto>(result);
        }
    }
}
