using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.IRepos
{
    public interface IUserRepo
    {
        Task<int> AddUser(User user);
        Task<IEnumerable<User>> GetAll();
    }
}
