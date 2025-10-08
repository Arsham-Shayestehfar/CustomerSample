using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Application.Customer.Commands
{
    public class CreateCustomerCommand : IRequest<Unit>
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
