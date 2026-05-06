using Bookstore.App.Data;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Repositories;

public class AuthorRepository(BookstoreDbContext context)
{
    public ICollection<Author> GetAllAuthors()
    {
        return context.Authors.ToList();
    }

    public void AddAuthor(Author author)
    {
        context.Authors.Add(author);
        context.SaveChanges();
    }

    public void DeleteAuthorById(int id)
    {
        var author = context.Authors.FirstOrDefault(a => a.Id == id);
        if (author != null)
        {
            context.Authors.Remove(author);
            context.SaveChanges();
        }
    }
    public List<Author> GetAuthorsByIds(List<int> ids)
    {
        return context.Authors
            .Where(a => ids.Contains(a.Id))
            .ToList();
    }
    public Author? GetAuthorById(int id)
    {
        return context.Authors.FirstOrDefault(a => a.Id == id);
    }

    public ICollection<Author> FindAuthorsBySurname(string surname)
    {
        return context.Authors
            .Where(a => a.Surname.Contains(surname))
            .ToList();
    }

    public void UpdateAuthor(Author author)
    {
        context.Authors.Update(author);
        context.SaveChanges();
    }

}
