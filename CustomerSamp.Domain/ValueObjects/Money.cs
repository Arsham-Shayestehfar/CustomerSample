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
        public Money(decimal value)
        {

            if (value <= 1)
                throw new ArgumentException();

            Value = value;

        }

        public static implicit operator decimal(Money money) => money.Value;
        public static implicit operator Money(decimal value)=> new Money(value);
    }
}
