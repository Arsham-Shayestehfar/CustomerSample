
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Application.Customer.Queries
{
    public record GetCustomerOrdersQuery(Guid id ) : IRequest<List<OrderDto>>;
   
    public record OrderDto(Guid Id, decimal Total);
}
