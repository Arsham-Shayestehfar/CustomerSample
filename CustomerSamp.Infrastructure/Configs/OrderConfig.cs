using CustomerSamp.Domain.Entites;
using CustomerSamp.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSamp.Infrastructure.Configs
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        private ValueConverter MoneyConverter = new ValueConverter<Money,decimal>(x=>
        x.Value , x=>  Money.Create(x));
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TotalAmount)
                .HasConversion(MoneyConverter)
                .HasColumnName("TotalAmount");
                
        }
    }
}
