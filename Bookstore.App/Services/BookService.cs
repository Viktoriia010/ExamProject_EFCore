using Bookstore.App.DTO;
using Bookstore.App.Repositories;
using Bookstore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Services;

public class BookService(BooksRepository booksRepository, GenreRepository genreRepository,AuthorRepository authorRepository, SaleRepository saleRepository, UserRepository userRepository, EditionRepository editionRepository)
{
    public ICollection<Book> GetAllBooks()
    {
        return booksRepository.GetAllBooks();
    }
    public ICollection<BookDTO> GetAllBooksDTO()
    {
        return booksRepository.GetAllBooks().Select(b => MapToDto(b)).ToList();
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

    public ICollection<Author> GetPopularAuthors()
    {
        var books = booksRepository.GetAllBooks();

        return books
             .SelectMany(b => b.Authors.Select(a => new
             {
                 Author = a,
                 Sales = saleRepository.CountSalesByBook(b.Id)
             }))
             .GroupBy(x => x.Author.Id)
             .OrderByDescending(g => g.Sum(x => x.Sales))
             .Take(5)
             .Select(g => g.First().Author)
             .ToList();
    }

    public ICollection<Genre> GetPopularGenres()
    {
        var books = booksRepository.GetAllBooks();

        return books
            .SelectMany(b => b.Genres.Select(g => new
            {
                Genre = g,
                Sales = saleRepository.CountSalesByBook(b.Id)
            }))
            .GroupBy(x => x.Genre.Id)
            .OrderByDescending(g => g.Sum(x => x.Sales))
            .Take(5)
            .Select(g => g.First().Genre)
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

    public Book UpdateBook(Book updatedBook,int id)
    {
        var existing = GetBookById(id);
        if (existing == null) throw new Exception("Book not found");
        else
        {
            existing.Title = updatedBook.Title;
            existing.StockQuantity = updatedBook.StockQuantity;
            existing.CurrentPrice   = updatedBook.CurrentPrice;
            existing.OriginalPrice = updatedBook.OriginalPrice;
            existing.PublicationYear = updatedBook.PublicationYear;
            existing.PagesNumber = updatedBook.PagesNumber;
            existing.Cost = updatedBook.Cost;
            if (updatedBook.Authors != null)
            {
                existing.Authors.Clear();
                foreach (var item in updatedBook.Authors)
                {
                    existing.Authors.Add(item);
                }
            }
            
            if (updatedBook.Genres != null)
            {
                existing.Genres.Clear();
                foreach (var item in updatedBook.Genres)
                {
                    existing.Genres.Add(item);
                }
            }
            
            if (updatedBook.Sales != null)
            {
                existing.Sales.Clear();
                foreach (var item in updatedBook.Sales)
                {
                    existing.Sales.Add(item);
                }
            }
            
          
                        existing.EditionId = updatedBook.EditionId;
       
        }
        booksRepository.UpdateBook(existing);
        return existing;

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
 
    public BookDTO CreateBook(BookDTO dto)
    {
        var authorIds = dto.AuthorIds ?? new List<int>();
        var genreIds = dto.GenreIds ?? new List<int>();

        var authors = authorRepository.GetAuthorsByIds(authorIds);

        var genres = genreRepository.GetGenresByIds(genreIds);

        var book = new Book
        {
            Title = dto.Title,
            PagesNumber = dto.PagesNumber,
            PublicationYear = dto.PublicationYear,
            OriginalPrice = dto.OriginalPrice,
            CurrentPrice = dto.OriginalPrice,
            StockQuantity = dto.StockQuantity,
            EditionId = dto.EditionId,

            Authors = authors,
            Genres = genres
        };

        booksRepository.AddBook(book);
        return MapToDto(book);
    }

    public BookDTO MapToDto(Book book)
    {
        return new BookDTO
        {
            Id = book.Id,
            Title = book.Title,
            PagesNumber = book.PagesNumber,
            PublicationYear = book.PublicationYear,
            OriginalPrice = book.OriginalPrice,
            CurrentPrice = book.CurrentPrice,
            StockQuantity = book.StockQuantity,
            EditionId = book.EditionId,

            AuthorIds = book.Authors?.Select(a => a.Id).ToList(),
            GenreIds = book.Genres?.Select(g => g.Id).ToList()
        };
    }
    public AuthorDTO MapToDtoAuthor(Author author)
    {
        return new AuthorDTO
        {
            Id = author.Id,
            Name = author.Name,
            Surname = author.Surname,
            BookIds = author.Books?.Select(b => b.Id).ToList()
        };
    }
    public GenreDTO MapToDtoGenre(Genre genre)
    {
        return new GenreDTO
        {
            Id = genre.Id,
            Name = genre.Name,
            BookIds = genre.Books?.Select(b => b.Id).ToList()
        };
    }
    //public BookDTO UpdateBook(int id)
    //{
    //    var book = booksRepository.GetBookById(id);

    //    if (book == null)
    //        return null;

    //    book.Title = dto.Title;
    //    book.PagesNumber = dto.PagesNumber;
    //    book.PublicationYear = dto.PublicationYear;
    //    book.OriginalPrice = dto.OriginalPrice;
    //    book.CurrentPrice = dto.CurrentPrice;
    //    book.StockQuantity = dto.StockQuantity;
    //    book.EditionId = dto.EditionId;

    //    var authorIds = dto.AuthorIds ?? new List<int>();
    //    var genreIds = dto.GenreIds ?? new List<int>();

    //    var authors = authorRepository.GetAllAuthors();
    //    book.Authors = authors
    //        .Where(a => authorIds.Contains(a.Id))
    //        .ToList();
    //    var genres = genreRepository.GetAllGenres();
    //    book.Genres = genres
    //        .Where(g => genreIds.Contains(g.Id))
    //        .ToList();

    //    booksRepository.UpdateBook(book);

    //    return MapToDto(book);
    //}

}
