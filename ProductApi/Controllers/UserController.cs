using Business.Abstract;
using Entities.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById([FromRoute] int id)
        {
            var product = await userService.GetUserByIdAsync(id);
            return product != null ? Ok(product) : NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetUserAll()
        {
            return Ok(await userService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserDto user)
        {
            var createdUser = await userService.AddAsync(user);
            return StatusCode(201, createdUser);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUser([FromRoute] int id, [FromBody] UserDto user)
        {
            // Your logic to update the user by id
            var updatedUser = await userService.UpdateAsync(user);
            return updatedUser != null ? Ok(updatedUser) : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser([FromRoute] int id)
        {
            // Your logic to delete the user by id
            await userService.DeleteAsync(id);
            return Ok();
        }
    }
}

