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
        private Age(int value)
        {

            Value = value; 

        }

        public static Age Create(int value)
        {
            if (value < 1 || value > 120)
                throw new ArgumentException("Age must be between 1 and 120.");
            return new Age(value);
        }

        public static implicit operator int(Age age) => age.Value;
        public static implicit operator Age(int value) => new Age(value);
    }
}
