using CustomerSamp.Domain.Entites;
using CustomerSamp.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Infrastructure.Configs
{
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
        private ValueConverter NameConverter = new ValueConverter<Name, string>(x =>
        x.Value, x =>  Name.Create (x));
        private ValueConverter AgeConverter = new ValueConverter<Age, int>(x =>
        x.Value, x =>  Age.Create (x));

        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(c => c.Name)
            .HasConversion(NameConverter)
            .HasColumnName("Name")
            .HasMaxLength(100);

            builder.Property(c => c.Age)
           .HasConversion(AgeConverter)
           .HasColumnName("Age");


            builder.HasMany(c => c.Orders)
                .WithOne()
                .HasForeignKey(o => o.CustomerId);



        }
    }
}
