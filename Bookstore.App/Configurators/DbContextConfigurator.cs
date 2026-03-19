using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Configurators;

public static class DbContextConfigurator
{
    public static void Configure(DbContextOptionsBuilder options)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        options.UseSqlServer(
            configuration.GetConnectionString("MSSQLConnection"));
    }
}
