using Application.DTOs.Responses;
using Application.DTOs.Resquests;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IServices
{
    public  interface IUserService
    {
        Task<string> AddUser(UserRequestDto user);
        Task<IEnumerable<UserResponseDto>> GetAll();
    }
}
