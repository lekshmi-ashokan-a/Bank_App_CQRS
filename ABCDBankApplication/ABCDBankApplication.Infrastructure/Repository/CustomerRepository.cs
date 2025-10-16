using ABCDBankApplication.Domain.Entities;
using ABCDBankApplication.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCDBankApplication.Infrastructure.Repository
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(BankDbContext context) : base(context)
        {
        }
    }

}
