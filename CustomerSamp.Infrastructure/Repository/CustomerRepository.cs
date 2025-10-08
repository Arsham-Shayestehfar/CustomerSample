using CustomerSamp.Domain.Entites;
using CustomerSamp.Domain.Repository;
using CustomerSamp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Infrastructure.Repository
{
    public class CustomerRepository : ICustomerRepository
    {

        private readonly CustomerSampDbContext _db;
        public CustomerRepository(CustomerSampDbContext db) => _db = db;
        public async Task AddAsync(Customer customer, CancellationToken ct)
         => await _db.Customers.AddAsync(customer, ct);

        public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct)
           => await _db.Customers
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        public async Task SaveChangesAsync(CancellationToken ct)
          => await _db.SaveChangesAsync(ct);
    }
}
