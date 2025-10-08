using CustomerSamp.Domain.Entites;
using CustomerSamp.Infrastructure.Configs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Infrastructure.Data
{
    public class CustomerSampDbContext : DbContext
    {

        public DbSet<Customer > Customers { get; set; }
        public DbSet<Order >  Orders { get; set; }


        public CustomerSampDbContext(DbContextOptions<CustomerSampDbContext> options) : base(options)
        {
             
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfiguration(new CustomerConfig());
           modelBuilder.ApplyConfiguration(new OrderConfig());
        }
    }
}
