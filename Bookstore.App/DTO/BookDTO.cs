using Bookstore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.DTO;

public class BookDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PagesNumber { get; set; }
    public DateTime PublicationYear { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public int StockQuantity { get; set; }
    public int EditionId { get; set; }

    public List<int> AuthorIds { get; set; }
    public List<int> GenreIds { get; set; }
}
