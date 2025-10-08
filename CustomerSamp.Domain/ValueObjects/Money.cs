using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Domain.ValueObjects
{
    public class Money
    {
        public decimal Value { get; }
        private Money() { }

        private Money(decimal value)
        {
            Value = value;
        }

        public static Money Create(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");
            return new Money(amount);
        }

        public static implicit operator decimal(Money money) => money.Value;
        public static implicit operator Money(decimal value)=> new Money(value);
    }
}
