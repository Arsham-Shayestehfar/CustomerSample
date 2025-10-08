using CustomerSamp.Domain.Repository;
using CustomerSamp.Domain.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Application.Customer.Commands.Handlers
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Unit>
    {
        private readonly ICustomerRepository _repo;

        public CreateCustomerCommandHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<Unit> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var name = Name.Create(request.Name);
            var age = Age.Create(request.Age);
           var customer = new Domain.Entites.Customer(request.Name, request.Age);
            await _repo.AddAsync(customer,cancellationToken);
            await _repo.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
