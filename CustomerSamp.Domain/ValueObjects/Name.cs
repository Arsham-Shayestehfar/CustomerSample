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

        private Name() { }

        private Name(string value)
        {
            Value = value.Trim();
        }

        public static Name Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Customer name cannot be empty.");

            if (value.Length < 2)
                throw new ArgumentException("Customer name must have at least 2 characters.");

            return new Name(value);
        }
        //public Name(string value)
        //{
        //    if (string.IsNullOrEmpty(value))
        //        throw new ArgumentException();
        //    if (value.Length > 50)
        //        throw new ArgumentException();

        //    Value = value;

        //}

        public static implicit operator string(Name name) => name.Value;
        public static implicit operator Name(string value) => new Name(value);
    }
}
