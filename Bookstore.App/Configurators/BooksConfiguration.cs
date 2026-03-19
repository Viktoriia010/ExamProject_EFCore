using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Configurators;

public class BooksConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder
            .HasMany(b => b.Authors)
            .WithMany(b => b.Books);

        builder
            .HasOne(b => b.Edition)
            .WithMany(e => e.Books)
            .HasForeignKey(b => b.EditionId);

        builder
            .Property(x => x.Title)
            .HasMaxLength(250)
            .IsRequired();

        builder
            .Property(b =>b.PublicationYear)
            .HasDefaultValueSql("SYSDATETIME()");

        builder.ToTable(t => t.HasCheckConstraint("CK_Book_Pages_Number", "[PagesNumber] > 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_Book_Price", "[CurrentPrice] > 0 AND [OriginalPrice] > 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_Book_Quantity", "[StockQuantity] >= 0"));

    }
}
