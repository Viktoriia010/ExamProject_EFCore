using Bookstore.App.DTO;
using Bookstore.App.Services;
using Bookstore.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Bookstore.App;

internal class Server
{
    readonly string _HOST = "http://127.0.0.1:8080/";
    static JsonSerializerOptions options = new JsonSerializerOptions
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private void print(string json, HttpListenerResponse res)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        res.ContentLength64 = bytes.Length;
        res.ContentType = "application/json; charset=utf-8";
        res.StatusCode = 200;
        using (Stream stream = res.OutputStream)
        {
            stream.Write(bytes, 0, bytes.Length);
        }
    }
    public async Task RunServer(BookService bookService)
    {
        HttpListener server = new HttpListener();
        server.Prefixes.Add(_HOST);
        server.Start();
        Console.WriteLine($"Server has been started {_HOST}");

        while (true)
        {
            try
            {
                HttpListenerContext ctx = await server.GetContextAsync();
                HttpListenerRequest req = ctx.Request;
                HttpListenerResponse res = ctx.Response;

                if (req.HttpMethod == "GET")
                {
                    Console.WriteLine($"Request: {req.Url} {req.HttpMethod} {req.Url?.AbsolutePath}");
                    string? param = req.Url?.AbsolutePath;
                    Console.WriteLine(param);
                    if (param == null)
                    {
                        param = "/";
                    }
                    else if (param == "/books")
                    {
                        // base url
                        //query params
                        var queryString = req.QueryString;
                        string author = queryString["authors"];

                        if (!author.IsNullOrEmpty())
                        {

                            Console.WriteLine($"AUTHOR: {author}");
                            var booksByAuthor = bookService.FindBooksByAuthor(author);
                            List<BookDTO> booksDTO = new List<BookDTO>();
                            foreach (var item in booksByAuthor)
                            {
                                booksDTO.Add(bookService.MapToDto(item));

                            }
                            print(JsonSerializer.Serialize(booksDTO, options), res);

                            if (booksDTO.Count == 0)
                            {
                                var responsObj = new
                                {
                                    message = "Книг з таким автором не знайдено"
                                };
                                print(JsonSerializer.Serialize(responsObj, options), res);
                                

                            }

                        }
                        else
                        {
                            var books = bookService.GetAllBooksDTO();

                            string json = "";
                            json += JsonSerializer.Serialize(books, options);

                            print(json, res);
                        }
                        
                    }
                    else if (param.StartsWith("/books/"))
                    {
                        if (param.EndsWith("/popular"))
                        {
                            var books = bookService.GetPopularBooks();
                            List<BookDTO> bookDTOs = new List<BookDTO>();
                            foreach (var item in books)
                            {
                                var book = bookService.MapToDto(item);
                                bookDTOs.Add(book);

                            }
                            if (bookDTOs.Count == 0)
                            {
                                var responsObj = new
                                {
                                    message = "Популярних книг не знайдено"
                                };
                                
                                print(JsonSerializer.Serialize(responsObj, options), res);
                               
                            }
                            else
                            {
                                string json = JsonSerializer.Serialize(bookDTOs, options);
                                print(json, res);
                            }


                        }
                        else if (param.EndsWith("/popular/genres"))
                        {
                            var genres = bookService.GetPopularGenres();
                            List<GenreDTO> genreDTOs = new List<GenreDTO>();
                            foreach (var item in genres)
                            {
                                var genre = bookService.MapToDtoGenre(item);
                                genreDTOs.Add(genre);

                            }
                            if (genreDTOs.Count == 0)
                            {
                                var responsObj = new
                                {
                                    message = "Популярних жанрів не знайдено"
                                };
                                print(JsonSerializer.Serialize(responsObj, options), res);
                            }
                            else
                            {
                                string json = JsonSerializer.Serialize(genreDTOs, options);
                                print(json, res);

                            }


                        }
                        else if (param.EndsWith("/popular/authors"))
                        {
                            var authors = bookService.GetPopularAuthors();
                            List<AuthorDTO> authorDTOs = new List<AuthorDTO>();
                            foreach (var item in authors)
                            {
                                var author = bookService.MapToDtoAuthor(item);
                                authorDTOs.Add(author);

                            }
                            if (authorDTOs.Count == 0)
                            {
                                var responsObj = new
                                {
                                    message = "Популярних авторів не знайдено"
                                };
                                print(JsonSerializer.Serialize(responsObj, options), res);
                                
                            }
                            else
                            {
                                string json = JsonSerializer.Serialize(authorDTOs, options);
                                print(json, res);

                            }


                        }
                        else if (param.EndsWith("/new"))
                        {
                            var books = bookService.GetNewArrivals();
                            List<BookDTO> bookDTOs = new List<BookDTO>();
                            foreach (var item in books)
                            {
                                var book = bookService.MapToDto(item);
                                bookDTOs.Add(book);

                            }
                            if (bookDTOs.Count == 0)
                            {
                                var responsObj = new
                                {
                                    message = "Новинок не знайдено"
                                };
                                print(JsonSerializer.Serialize(responsObj, options), res) ;
                                
                            }
                            else
                            {
                                string json = JsonSerializer.Serialize(bookDTOs, options);
                                print(json, res);
                            }

                        }
                        else
                        {
                            string[] parts = param.Split("/");
                            int id = int.Parse(parts[2]);
                            var books = bookService.GetAllBooksDTO();
                            foreach (var item in books)
                            {
                                if (item.Id == id)
                                {
                                    string json = JsonSerializer.Serialize(item, options);
                                    print(json, res);
                                }
                            }

                        }
                    }
                   


                }
                else if (req.HttpMethod == "POST")
                {//зчитування тіла запиту
                    string body = "";
                    using (var reader = new StreamReader(req.InputStream, req.ContentEncoding))
                    {
                        body = await reader.ReadToEndAsync();
                        try
                        {
                            var book = JsonSerializer.Deserialize<BookDTO>(body);
                            Console.WriteLine($"Book: {book.Title} ");
                            var dto = bookService.CreateBook(book);
                            string json = JsonSerializer.Serialize(dto, options);
                            print(json, res);

                        }
                        catch (Exception ex)
                        {

                            Console.WriteLine(ex.Message);
                        }
                    }

                }
                else if(req.HttpMethod == "PUT")
                {
                    string body = "";
                    Console.WriteLine($"Request: {req.Url} {req.HttpMethod} {req.Url?.AbsolutePath}");
                    string? param = req.Url?.AbsolutePath;
                    Console.WriteLine(param);

                    using (var reader = new StreamReader(req.InputStream, req.ContentEncoding))
                    {
                        body = await reader.ReadToEndAsync();
                        try
                        {
                            string[] parts = param.Split("/");
                            int id = int.Parse(parts[2]);
                            var book = JsonSerializer.Deserialize<Book>(body);
                            Console.WriteLine(book.Title);
                            Console.WriteLine(id);
                            var newBook = bookService.UpdateBook(book, id);
                            var dto = bookService.MapToDto(newBook);
                            string json = JsonSerializer.Serialize(dto, options);
                            print(json, res);
                            
                        }
                        catch (Exception ex)
                        {

                            Console.WriteLine(ex.Message);
                        }
                    }
                    
                }
                else if(req.HttpMethod == "DELETE")
                {
                    Console.WriteLine($"Request: {req.Url} {req.HttpMethod} {req.Url?.AbsolutePath}");
                    string? param = req.Url?.AbsolutePath;
                    Console.WriteLine(param);


                    try
                    {
                        string[] parts = param.Split("/");
                        int id = int.Parse(parts[2]);
                        bookService.DeleteBookById(id);
                        var resp = new
                        {
                            Message = "Книгу видалено"
                        };
                        string json = JsonSerializer.Serialize(resp, options);
                        print(json, res);
                            
                    }
                    catch (Exception ex)
                    {

                        Console.WriteLine(ex.Message);
                        string json = JsonSerializer.Serialize(ex.Message, options);
                        print(json, res);
                    }
                    
                    
                }
                res.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}


