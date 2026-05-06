using Bookstore.App.Data;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Repositories;

public class BooksRepository(BookstoreDbContext context)
{
    public ICollection<Book> GetAllBooks()
    {
        return context.Books.Include(b => b.Authors).Include(b => b.Edition).Include(b => b.Genres).ToList();
    }

    public void AddBook(Book book)
    {
        context.Books.Add(book);
        context.SaveChanges();
    }

    public void DeleteBookById(int id)
    {
        var book = context.Books.FirstOrDefault(b => b.Id == id);
        if(book != null)
        {
            context.Books.Remove(book);
            context.SaveChanges();
        }
        else
        {
            throw new Exception("Book not found");
        }
    }

    public void UpdateBook(Book updatedBook)
    {
        context.Books.Update(updatedBook);
        context.SaveChanges();
    }

    public Book? GetBookById(int id)
    {
        return context.Books
            .Include(b => b.Authors)
            .Include(b => b.Edition)
            .Include(b=> b.Genres)
            .FirstOrDefault(b => b.Id == id);
    }

    public ICollection<Book> FindBooksByName(string name)
    {
        return context.Books .Include(b => b.Authors)
            .Include(b => b.Edition)
            .Include(b => b.Genres)
            .Where(b => b.Title.Contains(name))
            .ToList();
    }

    public ICollection<Book> FindBookByAuthor(string authorName)
    {
        return context.Books
            .Include(b => b.Authors)
            .Where(b => b.Authors.Any(a => a.Name == authorName || a.Surname == authorName))
            .ToList();
      
    }

    public void DecreaseBookQuantity(int id, int quantity)
    {
        var book = context.Books.FirstOrDefault(b => b.Id == id);

        if (book == null || book.StockQuantity < quantity)
            throw new Exception("Not enough books");

        book.StockQuantity -= quantity;

        context.SaveChanges();
    }

    public ICollection<Book> FindBooksByGenre(string genre)
    {
        return context.Books
            .Include(b => b.Genres)
            .Where(b => b.Genres.Any(g => g.Name == genre))
            .ToList();
    }
}
