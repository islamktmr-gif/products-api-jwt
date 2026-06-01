using Business.Abstract;
using Business.Concrete;
using Entities.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/role")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRolService _rolService;

        public RoleController(IRolService rolService)
        {
            _rolService = rolService;
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById([FromRoute] int id)
        {
            var product = await _rolService.GetRoleByIdAsync(id);
            return product != null ? Ok(product) : NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetRoleAll()
        {
            return Ok(await _rolService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto role)
        {
            var createdRole = await _rolService.AddAsync(role);
            return StatusCode(201, createdRole);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRole([FromRoute] int id, [FromBody] RoleDto role)
        {
            // Your logic to update the role by id
            var updatedRole = await _rolService.UpdateAsync(role);
            return updatedRole != null ? Ok(updatedRole) : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRole([FromRoute] int id)
        {
            // Your logic to delete the role by id
            await _rolService.DeleteAsync(id);
            return Ok();
        }
    }
}
