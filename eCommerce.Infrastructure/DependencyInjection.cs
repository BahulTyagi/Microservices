using eCommerce.Core.Repository;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure;

    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection service)
        {

        service.AddScoped<IUsersRepository, UserRepository>();
        service.AddTransient<DapperDbContext>();

        return service;

        }
    }

