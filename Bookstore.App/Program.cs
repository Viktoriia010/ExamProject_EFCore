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
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection(); 

            services.AddDbContext<BookstoreDbContext>(options =>
            {
                DbContextConfigurator.Configure(options);
            });

            services.AddScoped<BookService>();
    
                                           
            var provider = services.BuildServiceProvider();


            using var scope = provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BookstoreDbContext>();


            if (context.Database.CanConnect())
            {
                BookService bookservice = new BookService(new BooksRepository(context), new GenreRepository(context), new AuthorRepository(context),  new SaleRepository(context), new UserRepository(context), new EditionRepository(context));
                new BookMeneger(bookservice);
                Console.WriteLine("Пiдключення до БД встановлено");
                await new Server().RunServer(bookservice);

            }
            else
            {
                Console.WriteLine("Не вдалось підключитись до БД");
            }

        
    }
    }
}
