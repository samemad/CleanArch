using Application.DTOs.Responses;
using Application.DTOs.Resquests;
using Application.IServices;
using Domain.Entities;
using Domain.IRepos;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserServiceImpl : IUserService
    {
        private readonly IUserRepo userRepo;
        public UserServiceImpl(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }
        public async Task<string> AddUser(UserRequestDto user)
        {
            // Input Validation
            if (string.IsNullOrEmpty(user.Name))
            {
                return Constants.NAME_IS_INVLIED_ERROR;
            }

            // Business validation

            // Mapping 

            var userEnitity = new User()
            {
                UserName = user.Name,
                PhoneNumber = user.PhoneNumber,
                ProfileId = user.ProfileId,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedBy = "System",
                CreatedAt = DateTime.Now,
            };

            var isAdded = await userRepo.AddUser(userEnitity);
            if (isAdded == 1)
                return Constants.USER_IS_ADDED_SUCCESSFULLY;
            else
                return Constants.USER_IS_ADDED_FAILED;

        }

        public async Task<IEnumerable<UserResponseDto>> GetAll()
        {
            var userlst = await userRepo.GetAll();
            return userlst.Select(s=> ModelConvert(s));
        }

        public UserResponseDto ModelConvert(User user)
        {
            return new UserResponseDto()
            {
                Id = user.Id,
                UserName = user.UserName,
                PhoneNumber = user.PhoneNumber,
                ProfileId = user.ProfileId,
                IsActive=user.IsActive,
                Email = user.Email,
                CreatedBy = user.CreatedBy,
                CreatedAt = user.CreatedAt,

            };
        }
    }
}
