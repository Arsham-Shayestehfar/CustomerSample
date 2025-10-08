using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Domain.ValueObjects
{
    public  class Age
    {
        public int Value { get; }
        public Age(int value)
        {
           
            if (value <1 )
                throw new ArgumentException();

            Value = value;

        }

        public static implicit operator int(Age age) => age.Value;
        public static implicit operator Age(int value) => new Age(value);
    }
}
