using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ABCDBankApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ABCDBankApplication.Infrastructure
{
    public class BankDbContext :DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customer { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Account> Account { get; set; }
    }
}
