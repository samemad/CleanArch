using Dapper;
using Domain.Entities;
using Domain.IRepos;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class UserRepoImpl : IUserRepo
    {
        public async Task<int> AddUser(User user)
        {
            using (IDbConnection connection = new SqlConnection("Data Source=DESKTOP-C016KH9\\MOAYAD; Initial Catalog=TestCleanArchitDB;Integrated Security=True; TrustServerCertificate=True"))
            {
                connection.Open();
                var result = await connection.ExecuteAsync(Constants.AddNew, user);
                return result;
            }
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            using (IDbConnection connection = new SqlConnection("Data Source=DESKTOP-C016KH9\\MOAYAD; Initial Catalog=TestCleanArchitDB;Integrated Security=True; TrustServerCertificate=True"))
            {
                connection.Open();
                return await connection.QueryAsync<User>(Constants.GetAll);
            }
        }
    }
}
