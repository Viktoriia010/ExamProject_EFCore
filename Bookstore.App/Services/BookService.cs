using Bookstore.App.Repositories;
using Bookstore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Services;

public class BookService(BooksRepository booksRepository, SaleRepository saleRepository, UserRepository userRepository, EditionRepository editionRepository)
{
    public ICollection<Book> GetAllBooks()
    {
        return booksRepository.GetAllBooks();
    }

    public ICollection<Edition> GetAllEditions()
    {
        return editionRepository.GetAllEditions();
    }

    public ICollection<User> GetAllUsers()
    {
        return userRepository.GetAllUsers();
    }

    public ICollection<Book> GetPopularBooks()
    {
        return booksRepository.GetAllBooks()
            .OrderByDescending(b => saleRepository.CountSalesByBook(b.Id))
            .Take(5)
            .ToList();
    }

    public ICollection<string> GetPopularAuthors()
    {
        var books = booksRepository.GetAllBooks();

        return books
            .SelectMany(b => b.Authors)
            .GroupBy(a => a.Name + " " + a.Surname)
            .OrderByDescending(g => g.Count())
            .Take(5)
            .Select(g => g.Key)
            .ToList();
    }

    public ICollection<string> GetPopularGenres()
    {
        var books = booksRepository.GetAllBooks();

        return books
            .SelectMany(b => b.Genres)
            .GroupBy(g => g.Name)
            .OrderByDescending(g => g.Count())
            .Take(5)
            .Select(g => g.Key)
            .ToList();
    }
    public void AddBook(Book book)
    {
        book.CurrentPrice = book.OriginalPrice;
        booksRepository.AddBook(book);
    }

    public void DeleteBookById(int id)
    {
        booksRepository.DeleteBookById(id);
    }

    public void UpdateBook(Book updatedBook)
    {
        var existing = booksRepository.GetBookById(updatedBook.Id);
        if (existing == null) throw new Exception("Book not found");

        booksRepository.UpdateBook(updatedBook);

    }

    public Book? GetBookById(int id)
    {
        return booksRepository.GetBookById(id);
    }

    public ICollection<Book> FindBooksByName(string name)
    {
        return booksRepository.FindBooksByName(name);
    }

    public ICollection<Book> FindBooksByAuthor(string authorName)
    {
        return booksRepository.FindBookByAuthor(authorName);

    }

    public void SellBook(int bookId, int quantity, int userId)
    {
        var user = userRepository.GetUserById(userId);

        if (user == null) throw new Exception("User not found");

        if (quantity <= 0)
            throw new Exception("Quantity must be greater than 0");

        var book = booksRepository.GetBookById(bookId);
        if (book == null) throw new Exception("Book not found");

        booksRepository.DecreaseBookQuantity(bookId, quantity);

        var sale = new Sale
        {
            BookId = bookId,
            UserId = userId,
            Quantity = quantity,
            SaleDate = DateTime.Now,
            Price = book.CurrentPrice
        };

        saleRepository.AddSale(sale);
    }

    public void WriteOffBook(int id, int quantity)
    {
        if (quantity <= 0)
            throw new Exception("Invalid quantity");

        booksRepository.DecreaseBookQuantity(id, quantity);
    }


    public ICollection<Book> FindBooksByGenre(string genre)
    {
        return booksRepository.FindBooksByGenre(genre);
    }

    public void ApplyDiscount(int bookId, decimal discountPercent)
    {
        var book = booksRepository.GetBookById(bookId);
        if (book == null) throw new Exception("Book not found");
        book.CurrentPrice = book.OriginalPrice * (1 - discountPercent / 100);

        booksRepository.UpdateBook(book);
    }

    public ICollection<Book> GetNewArrivals()
    {
        var books = booksRepository.GetAllBooks();
        var currentYear = DateTime.Now.Year;
        return books
            .Where(b => b.PublicationYear.Year >= currentYear - 1) 
            .OrderByDescending(b => b.PublicationYear)
            .ToList();
    }
}
