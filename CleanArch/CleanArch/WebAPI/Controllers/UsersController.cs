using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
using Application.IServices;
using Application.DTOs.Resquests;
using Application.DTOs.Responses;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;

        public UsersController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpPost]
        public async Task<string> AddUser(UserRequestDto mdl)
        {
            return await userService.AddUser(mdl);
        }
        [HttpGet]
        public async Task<IEnumerable<UserResponseDto>> GetUser()
        {
            return await userService.GetAll();
        }
    }
}
