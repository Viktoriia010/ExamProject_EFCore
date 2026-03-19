using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Configurators;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder
            .HasOne(s => s.User)
            .WithMany(u => u.Sales)
            .HasForeignKey(s => s.UserId);

        builder
            .HasOne(s => s.Book)
            .WithMany(b => b.Sales)
            .HasForeignKey(s => s.BookId);

        builder
            .Property(s => s.Quantity)
            .IsRequired();

        builder
           .Property(s => s.SaleDate)
           .IsRequired();

        builder
            .ToTable(t => t.HasCheckConstraint("CK_Sale_Quantity", "[Quantity] >= 0"));
    }
}
