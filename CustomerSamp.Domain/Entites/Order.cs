using CustomerSamp.Domain.Common;
using CustomerSamp.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Domain.Entites
{
    public class Order :BaseEntity
    {
        public Guid CustomerId { get; private set; }
        public Money TotalAmount { get; private set; }
        private Order() { }

        public Order(Guid customerId, Money total)
        {
            CustomerId = customerId;
            TotalAmount = total;
        }
    }
}
