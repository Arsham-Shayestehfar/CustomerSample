using CustomerSamp.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Domain.Repository
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer, CancellationToken ct);
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
