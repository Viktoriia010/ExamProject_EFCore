using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Configurators;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .Property(x => x.Login)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .HasIndex(u => u.Login)
            .IsUnique();

        builder
            .Property(x => x.Email)
            .HasMaxLength(150)
            .IsRequired();
    }
}
