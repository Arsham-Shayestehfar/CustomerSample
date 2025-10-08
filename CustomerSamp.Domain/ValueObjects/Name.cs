using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Domain.ValueObjects
{
    public class Name
    {
        public string Value { get; }
        public Name(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException();
            if (value.Length > 50)
                throw new ArgumentException();

            Value = value;

        }

        public static implicit operator string(Name name) => name.Value;
        public static implicit operator Name(string value) => new Name(value);
    }
}
