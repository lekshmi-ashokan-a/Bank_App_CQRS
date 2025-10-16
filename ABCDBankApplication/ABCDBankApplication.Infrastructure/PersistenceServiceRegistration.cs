using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ABCDBankApplication.Domain.Repository;
using ABCDBankApplication.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ABCDBankApplication.Infrastructure
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services,IConfiguration configuration)
        {
            
            //Add Mysql Connection
            services.AddDbContext<BankDbContext>(options =>
                options.UseMySql(
                    configuration.GetConnectionString("BankDbConnection"),
                    new MySqlServerVersion(new Version(8, 0, 36))
                )
            );
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            return services;
        }

    }
}
