using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Bookstore.Domain.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PagesNumber { get; set; }
    public DateTime PublicationYear { get; set; }
    public decimal Cost { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal OriginalPrice { get; set; }
    public int StockQuantity { get; set; } 
    public ICollection<Author> Authors { get; set; }    
    public ICollection<Genre> Genres { get; set; }    
    public int EditionId { get; set; }
    public Edition Edition { get; set; }
    public ICollection<Sale> Sales { get; set; }
    //public int ContinuationId { get; set; } ////продовження
}
