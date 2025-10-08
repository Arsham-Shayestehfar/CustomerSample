using CustomerSamp.Domain.Common;
using CustomerSamp.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Domain.Entites
{
    public class Customer : BaseEntity
    {
        private readonly List<Order> _orders = new();
        public Name Name { get; private set; }
        public Age Age { get; private set; }

        public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

        private Customer() { }


        public Customer(Name name, Age age)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Age = age ?? throw new ArgumentNullException(nameof(age));


        }

        public void AddOrder(Money total)
        {
            var order = new Order(Id, total);
            _orders.Add(order);
        }
    }
}
