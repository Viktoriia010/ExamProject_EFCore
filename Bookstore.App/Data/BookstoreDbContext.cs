using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Bookstore.App.Configurators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookstore.Domain.Entities;

namespace Bookstore.App.Data;

public class BookstoreDbContext: DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Edition> Editions { get; set; }
    public DbSet<Sale> Sales  { get; set; }
    public DbSet<User> Users  { get; set; }

    public BookstoreDbContext(DbContextOptions<BookstoreDbContext> options) : base(options)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new BooksConfiguration());
        modelBuilder.ApplyConfiguration(new AuthorsConfiguration());
        modelBuilder.ApplyConfiguration(new EditionConfiguration());
        modelBuilder.ApplyConfiguration(new GenresConfiguration());
        modelBuilder.ApplyConfiguration(new SaleConfiguration());
    }
}
