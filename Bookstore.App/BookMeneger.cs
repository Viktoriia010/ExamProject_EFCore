using Bookstore.App.Services;
using Bookstore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App;

public class BookMeneger(BookService bookService)
{
    public void Run()
    {
        while (true) {
            Console.WriteLine(" 0 - Exit");
            Console.WriteLine(" 1 - Current amount of books in store");
            Console.WriteLine(" 2 - Show all books");
            Console.WriteLine(" 3 - Add book");
            Console.WriteLine(" 4 - Delete book");
            Console.WriteLine(" 5 - Edit book settings");
            Console.WriteLine(" 6 - Sell book");
            Console.WriteLine(" 7 - Write off book");
            Console.WriteLine(" 8 - Put book on action");
            Console.WriteLine(" 9 - Hold book for a user");
            Console.WriteLine(" 10 - Search book");
            Console.WriteLine(" 11 - View list of new books");
            Console.WriteLine(" 12 - View list of popular books");
            Console.WriteLine(" 13 - View list of popular authors");
            Console.WriteLine(" 14 - View list of popular genres");
            Console.WriteLine("Enter menu option: ");
            int option = Convert.ToInt32(Console.ReadLine());


            switch (option)
            {
                case 0:
                    return;
                case 1:
                    CurrentAmountOfBooks();
                    break;
                case 2:
                    ShowAllBooks();
                    break;
                case 3:
                    AddBook();
                    break;
                case 4:
                    DeleteBook();
                    break;
                case 5:
                    EditBookSettings();
                    break;
                case 6:
                    SellBook();
                    break;
                case 7:
                    WriteOffBook();
                    break;
                case 8:
                    PutBookOnAction();
                    break;
                case 9:
                    HoldBookForUser();
                    break;
                case 10:
                    SearchBook();
                    break;
                case 11:
                    ShowListOfNewBook();
                    break;
                case 12:
                    ShowListOfPopularBook();
                    break;
                case 13:
                    ShowListOfPopularAuthors();
                    break;
                case 14:
                    ShowListOfPopularGenres();
                    break;
                default:
                    Console.WriteLine("Wrong option");
                    break;
            }
        }

        
    }

    private void ShowListOfPopularBook()
    {
        var books = bookService.GetPopularBooks();

        foreach (var book in books)
        {
            Console.WriteLine($"\t{book.Title}");
        }
    }

    private void ShowListOfPopularAuthors()
    {
        var authors = bookService.GetPopularAuthors();

        foreach (var author in authors)
        {
            Console.WriteLine($"\t{author}");
        }
    }
    private void ShowListOfPopularGenres()
    {
        var genres = bookService.GetPopularGenres();

        foreach (var genre in genres)
        {
            Console.WriteLine($"\t {genre}");
        }
    }

    private void ShowListOfNewBook()
    {
        var books = bookService.GetNewArrivals();
        foreach (var book in books)
        {
            PrintBook(book);
        }
    }
    private void SearchBook()
    {
        try
        {
           
            while (true)
            {
                Console.WriteLine(" 0 - Exit");
                Console.WriteLine(" 1 - Search book by name");
                Console.WriteLine(" 2 - Search book by author");
                Console.WriteLine(" 3 - Search book by genre");
                Console.WriteLine("Enter menu option: ");
                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }


                switch (option)
                {
                    case 0:
                        return;
                    case 1:
                        {
                            Console.WriteLine("Enter book title: ");
                            string title = Console.ReadLine();
                            var books = bookService.FindBooksByName(title);
                            foreach (var book in books)
                            {
                                PrintBook(book);
                            }
                        }
                        
                        break;
                    case 2:
                        {

                            Console.WriteLine("Enter book author: ");
                            string author = Console.ReadLine();
                            var books = bookService.FindBooksByAuthor(author);
                            foreach (var book in books)
                            {
                                PrintBook(book);
                            }
                        }
                        break;

                    case 3:
                        {
                            Console.WriteLine("Enter book genre: ");
                            string genre = Console.ReadLine();
                            var books = bookService.FindBooksByGenre(genre);
                            foreach (var book in books)
                            {
                                PrintBook(book );
                            }
                        }
                        
                        break;
                    default:
                        Console.WriteLine("Wrong option");
                        break;

                }
        
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void HoldBookForUser()
    {
        //bookService.
    }
    private void CurrentAmountOfBooks()
    {
        var books = bookService.GetAllBooks();
        foreach (var book in books)
        {
            Console.WriteLine($"{book.Id} {book.Title} - {book.StockQuantity}");
        }
        int amount = books.Sum(b => b.StockQuantity);
        Console.WriteLine($"Current amount of books: {amount}");
    }
    private void ShowAllBooks()
    {
        var books = bookService.GetAllBooks();
        foreach (var book in books)
        {
            PrintBook(book); 
        }
    }

    private void AddBook()
    {
        try
        {
            Console.WriteLine("Enter book title: ");
            string title = Console.ReadLine();
            Console.WriteLine("Enter book pages: ");
            int pages = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter publication date: ");
            DateTime year = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Enter price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Enter stock quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());
            var editions = bookService.GetAllEditions();
            foreach (var item in editions)
            {
                Console.WriteLine($"{item.Id} - {item.Name}");
            }
            Console.WriteLine("Enter edition id: ");
            int editionId = Convert.ToInt32(Console.ReadLine());
            bookService.AddBook(new Book
            {
                Title = title,
                PagesNumber = pages,
                PublicationYear = year,
                OriginalPrice = price,
                CurrentPrice = price,
                StockQuantity = quantity,
                EditionId = editionId
            });
            Console.WriteLine("Book aded sucsesfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void DeleteBook()
    {
        try
        {
            var books = bookService.GetAllBooks();
            foreach (var item in books)
            {
                Console.WriteLine($"{item.Id} - {item.Title}");
            }
            Console.WriteLine("Enter book id: ");
            int Id = Convert.ToInt32(Console.ReadLine());
            bookService.DeleteBookById(Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void EditBookSettings()
    {
        try
        {
            Console.WriteLine("Enter book id: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var book = bookService.GetBookById(id);
            if (book == null)
            {
                Console.WriteLine("Book not found");
                return;
            }
            while (true)
            {
                Console.WriteLine(" 0 - Exit");
                Console.WriteLine(" 1 - Edit title");
                Console.WriteLine(" 2 - Edit stock quantity");
                Console.WriteLine(" 3 - Edit publication date");
                Console.WriteLine(" 4 - Edit current price");
                Console.WriteLine(" 5 - Edit original price");
                Console.WriteLine(" 6 - Edit cost");
                Console.WriteLine(" 7 - Edit number of pages");
                Console.WriteLine("Enter menu option: ");
                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }


                switch (option)
                {
                    case 0:
                        return;
                    case 1:
                        {
                            Console.WriteLine("Enter new title: ");
                            book.Title = Console.ReadLine();
                        }
                        
                        break;
                    case 2:
                        {
                            Console.WriteLine("Enter new stock quantity: ");
                            book.StockQuantity = Convert.ToInt32(Console.ReadLine());
                        }
                        
                        break;

                    case 3:
                        {

                            Console.WriteLine("Enter new publication date: ");
                            book.PublicationYear = Convert.ToDateTime(Console.ReadLine());
                        }
                        break;
                    case 4:
                        {
                            Console.WriteLine("Enter new current price: ");
                            book.CurrentPrice = Convert.ToDecimal(Console.ReadLine());
                        }
                        
                        break;
                    case 5:
                        {
                            Console.WriteLine("Enter new original price: ");
                            book.OriginalPrice = Convert.ToDecimal(Console.ReadLine());
                        }
                        
                        break;
                    case 6:
                        {
                            Console.WriteLine("Enter new cost: ");
                            book.Cost = Convert.ToDecimal(Console.ReadLine());
                        }
                        
                        break;
                    case 7:
                        {
                             Console.WriteLine("Enter new number of pages: ");
                            book.PagesNumber = Convert.ToInt32(Console.ReadLine());
                        }
                  
                        break;
                    default:
                        Console.WriteLine("Wrong option");
                        break;
                            
                }
                bookService.UpdateBook(book, id);
                Console.WriteLine("Book updated!");
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void SellBook()
    {
        try
        {
            Console.WriteLine("Enter book id: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());
            var users = bookService.GetAllUsers();
            foreach (var item in users)
            {
                Console.WriteLine($"{item.Id} - {item.Login}");
            }
            Console.WriteLine("Enter user id: ");
            int id2 = Convert.ToInt32(Console.ReadLine());
            bookService.SellBook(id, quantity, id2);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

    private void WriteOffBook()
    {
        try
        {
            Console.WriteLine("Enter book id: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());
            bookService.WriteOffBook(id, quantity);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

    private void PutBookOnAction()
    {
        try
        {
            Console.WriteLine("Enter book id: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter discaont percent: ");
            int percent = Convert.ToInt32(Console.ReadLine());
            bookService.ApplyDiscount(id, percent);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void PrintBook(Book book)
    {
        string authors = string.Join(", ", book.Authors.Select(a => $"{a.Name} {a.Surname}"));
        string genres = string.Join(", ", book.Genres.Select(g => g.Name));
        string edition = book.Edition?.Name ?? "No edition";

        Console.WriteLine($"{book.Id} {book.Title} | Price: {book.CurrentPrice} | Pages: {book.PagesNumber}");
        Console.WriteLine($"   Authors: {authors}");
        Console.WriteLine($"   Genres: {genres}");
        Console.WriteLine($"   Edition: {edition}");
    }
}
