
using CustomerSamp.Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Application.Customer.Queries.Handler
{
    public class GetCustomerOrdersQueryHandler : IRequestHandler<GetCustomerOrdersQuery, List<OrderDto>>
    {
        private readonly ICustomerRepository _repo;

        public GetCustomerOrdersQueryHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<OrderDto>> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken)
        {
            var customer = await _repo.GetByIdAsync(request.id, cancellationToken);
            if (customer == null)
                return new List<OrderDto>();

            return customer.Orders
                .Select(o => new OrderDto(o.Id, o.TotalAmount.Value))
                .ToList();
        }
         
    
    }
}
