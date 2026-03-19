using Bookstore.App.Data;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Repositories;

public class SaleRepository(BookstoreDbContext context)
{
    //AddSale, GetSalesByBook, GetSalesByUser, GetSalesInPeriod

    public ICollection<Sale> GetAllSales()
    {
        return context.Sales.ToList();
    }

    public ICollection<Sale> GetSalesByBook(int bookId)
    {
        var seles = context.Sales.Where(s => s.BookId == bookId).ToList();
        return seles;
    }

    public ICollection<Sale> GetSalesByUser(int userId)
    {
        var seles = context.Sales.Where(s => s.UserId == userId).ToList();
        return seles;
    }

    public ICollection<Sale> GetSalesInPeriod(DateTime startDate, DateTime endDate)
    {
        var seles = context.Sales.Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate).ToList();
        return seles;
    }

    public int CountSalesByBook(int bookId)
    {
        return context.Sales.Count(s => s.BookId == bookId);
    }

    public int CountSalesByAuthor(int authorId)
    {
        return context.Sales
            .Include(s => s.Book)
            .ThenInclude(b =>b.Authors)
            .Count(s => s.Book.Authors.Any(a => a.Id == authorId));
    }


    public int CountSalesByGenre(int genreId)
    {
        return context.Sales
            .Include(s => s.Book)
            .ThenInclude(b => b.Genres)
            .Count(s => s.Book.Genres.Any(a => a.Id == genreId));
    }

    public void AddSale(Sale sale)
    {
        context.Sales.Add(sale);
        context.SaveChanges();
    }

    public void DeleteSaleById(int id)
    {
        var sale = context.Sales.FirstOrDefault(a => a.Id == id);
        if (sale != null)
        {
            context.Sales.Remove(sale);
            context.SaveChanges();
        }
    }

    public Sale? GetSaleById(int id)
    {
        return context.Sales.FirstOrDefault(a => a.Id == id);
    }

}
