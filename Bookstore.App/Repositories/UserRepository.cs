using Bookstore.App.Data;
using Bookstore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Repositories;

public class UserRepository(BookstoreDbContext context)
{
    public ICollection<User> GetAllUsers()
    {
        return context.Users.ToList();
    }

    public void AddUser(User user)
    {
        context.Users.Add(user);
        context.SaveChanges();
    }

    public void DeleteUserById(int id)
    {
        var user = context.Users.FirstOrDefault(a => a.Id == id);
        if (user != null)
        {
            context.Users.Remove(user);
            context.SaveChanges();
        }
    }

    public User? GetUserById(int id)
    {
        return context.Users.FirstOrDefault(a => a.Id == id);
    }

    public ICollection<User> FindUsersByLogin(string login)
    {
        return context.Users
            .Where(a => a.Login == login)
            .ToList();
    }

}


