using Microsoft.AspNetCore.Mvc;
using DotNetProject.Api.Models;
using DotNetProject.Api.Services;

namespace DotNetProject.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly UsersService _service;

        public UsersController(UsersService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<List<Users>>> GetAll() => Ok(await _service.GetUsers());

        // create user
        [HttpPost]
        public async Task<ActionResult<Users>> Create(Users user) => Ok(await _service.CreateUser(user));
    }
}

