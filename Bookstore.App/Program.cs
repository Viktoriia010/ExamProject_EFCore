using Bookstore.App.Configurators;
using Bookstore.App.Data;
using Microsoft.Extensions.DependencyInjection;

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

                Console.WriteLine("Пiдключення до БД встановлено");

            }
            else
            {
                Console.WriteLine("Не вдалось підключитись до БД");
            }

        
    }
    }
}
