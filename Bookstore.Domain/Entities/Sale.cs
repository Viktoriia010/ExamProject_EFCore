using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Domain.Entities;

public class Sale
{
    public int Id { get; set; } 
    public int BookId { get; set; }
    public Book Book { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int Quantity { get; set; } 
    public decimal Price { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.Now;
}
