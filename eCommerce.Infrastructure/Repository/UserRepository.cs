using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace eCommerce.Core.Repository
{
    public class UserRepository : IUsersRepository
    {

        private readonly DapperDbContext _dbContext;
        private readonly ILogger<UserRepository> _logger;
        public UserRepository(DapperDbContext dbContext, ILogger<UserRepository> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
        }

        public async Task<ApplicationUser?> AddUser(ApplicationUser user)
        {
            user.id = Guid.NewGuid(); // Assign a new GUID to the user

            string query = "INSERT INTO public.\"Users\"(\"UserId\",\"Email\",\"PersonName\",\"Gender\",\"Password\") VALUES (@id, @Email, @Name, @Gender, @Password)";

            int rowAffected = await _dbContext.DbConnection.ExecuteAsync(query, user);

            if (rowAffected > 0)
                return user;
            else
                return null;
        }
        public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
        {
            string query = "SELECT * FROM public.\"Users\" WHERE \"Email\"=@Email AND \"Password\"=@Password";

            var parameters = new { Email = email, Password = password };

            ApplicationUser? user = await _dbContext.DbConnection
                .QueryFirstOrDefaultAsync<ApplicationUser>(query,parameters);

            //string query = "SELECT * FROM public.\"Users\" WHERE \"Email\"=@email AND \"Password\"=@password";

            // ApplicationUser? user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query);
            _logger.LogDebug("USER IS BT: " + JsonSerializer.Serialize(user));
            if (user is not null)
                return user;
            else
                return null;
        }
    }
}
