using Bookstore.App.Configurators;
using Bookstore.App.Data;
using Bookstore.App.Repositories;
using Bookstore.App.Services;
using Bookstore.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.Intrinsics.X86;

namespace Bookstore.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var services = new ServiceCollection(); 

            services.AddDbContext<BookstoreDbContext>(options =>
            {
                DbContextConfigurator.Configure(options);
            });

            var provider = services.BuildServiceProvider();


            using var scope = provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BookstoreDbContext>();


            if (context.Database.CanConnect())
            {
                // -------------------------
                //        // 1. AUTHORS
                //        // -------------------------
                var authors = new List<Author>()
                {
                    new Author { Name = "Leo", Surname = "Tolstoy" },
                    new Author { Name = "Fyodor", Surname = "Dostoevsky" },
                    new Author { Name = "J.K.", Surname = "Rowling" }
                };
                //        context.Authors.AddRange(authors);

                //        // -------------------------
                //        // 2. GENRES
                //        // -------------------------
                var genres = new List<Genre>
                {
                    new Genre {  Name = "Classic" },
                    new Genre { Name = "Fantasy" },
                    new Genre { Name = "Mystery" }
                };
                //        context.Genres.AddRange(genres);

                //        // -------------------------
                //        // 3. USERS
                //        // -------------------------
                var users = new User
                {
                   Login = "admin", Email = "admin@bookstore.com" 
                };
                    //new User { Login = "user1", Email = "user1@gmail.com"},
                    //new User { Login = "user2", Email = "user2@gmail.com" }
                //        context.Users.AddRange(users);

                //        // -------------------------
                //        // 4. EDITIONS
                //        // -------------------------
                var editions = new List<Edition>
                {
                    new Edition { Name = "Penguin Classics" },
                    new Edition { Name = "Bloomsbury" },
                    new Edition {  Name = "Oxford Press" }
                };
                //        context.Editions.AddRange(editions);

                //-------------------------
                //5.BOOKS
                //------------------------ -
                //var book1 =
                //new Book
                //{

                //    Title = "War and Peace",
                //    Authors = new List<Author> { authors[0] },
                //    Genres = new List<Genre> { genres[0] },
                //    Edition = editions[0],
                //    PagesNumber = 1225,
                //    PublicationYear = new DateTime(1869, 1, 1),
                //    OriginalPrice = 500,
                //    CurrentPrice = 500,
                //    StockQuantity = 5
                //};
                //     new Book
                //     {

                //         Title = "Crime and Punishment",
                //         Authors = new List<Author> { authors[1] },
                //         Genres = new List<Genre> { genres[0] },
                //         Edition = editions[2],
                //         PagesNumber = 671,
                //         PublicationYear = new DateTime(1866, 1, 1),
                //         OriginalPrice = 400,
                //         CurrentPrice = 400,
                //         StockQuantity = 3

                //     },
                //    var book2 =
                //    new Book
                //{

                //    Title = "Harry Potter and the Philosopher's Stone",
                //    Authors = new List<Author> { authors[2] },
                //    Genres = new List<Genre> { genres[1], genres[2] },
                //    Edition = editions[1],
                //    PagesNumber = 309,
                //    PublicationYear = new DateTime(1997, 6, 26),
                //    OriginalPrice = 350,
                //    CurrentPrice = 350,
                //    StockQuantity = 10
                //};
                //};
                //context.Books.AddRange(books);

                // -------------------------
                // 6. SALES
                // -------------------------
                //var sales =
                //    new Sale
                //    {
                //        BookId = 3,
                //        UserId = 6,
                //        Quantity = 2,
                //        SaleDate = DateTime.Now.AddDays(-1),
                //        Price = 350
                //    };
                //new Sale
                //{
                //    BookId = 1,
                //    UserId = 5,
                //    Quantity = 1,
                //    SaleDate = DateTime.Now.AddDays(-2),
                //    Price = 500
                //};
                //    },

                //};
                //context.Sales.Add(sales);
                //context.SaveChanges();
                new BookMeneger(new BookService(new BooksRepository(context), new SaleRepository(context), new UserRepository(context), new EditionRepository(context))).Run();
                //Console.WriteLine("Пiдключення до БД встановлено");

            }
            else
            {
                Console.WriteLine("Не вдалось підключитись до БД");
            }

        
    }
    }
}
