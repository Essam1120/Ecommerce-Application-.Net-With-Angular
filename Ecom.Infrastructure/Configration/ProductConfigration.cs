using Ecom.Core.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Configration
{
    public class ProductConfigration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.NewPrice).HasColumnType("decimal(18,2)");
            builder.HasData(
            new Product
            {
                Id = 1,
                Name = "Laptop Dell",
                Description = "Dell Core i7 Laptop",
                NewPrice = 45000,
                CategoryId = 1
            },
            new Product
            {
                Id = 2,
                Name = "iPhone 15",
                Description = "Apple Smartphone",
                NewPrice = 55000,
                CategoryId = 1
            },
            new Product
            {
                Id = 3,
                Name = "T-Shirt",
                Description = "Cotton T-Shirt",
                NewPrice = 500,
                CategoryId = 2
            },
            new Product
            {
                Id = 4,
                Name = "Clean Code",
                Description = "Programming Book",
                NewPrice = 800,
                CategoryId = 3
            }
        );


        }
    }
}
