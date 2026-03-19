using Bookstore.App.Data;
using Bookstore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Repositories;

public class EditionRepository(BookstoreDbContext context)
{
    public ICollection<Edition> GetAllEditions()
    {
        return context.Editions.ToList();
    }

    public void AddEdition(Edition edition)
    {
        context.Editions.Add(edition);
        context.SaveChanges();
    }

    public void DeleteEditionById(int id)
    {
        var edition = context.Editions.FirstOrDefault(e => e.Id == id);
        if (edition != null)
        {
            context.Editions.Remove(edition);
            context.SaveChanges();
        }
    }

    public Edition? GetEditionById(int id)
    {
        return context.Editions.FirstOrDefault(e => e.Id == id);
    }

    public ICollection<Edition> FindEditionsByName(string name)
    {
        return context.Editions
            .Where(e => e.Name.Contains(name))
            .ToList();
    }

    public void UpdateEdition(Edition edition)
    {
        context.Editions.Update(edition);
        context.SaveChanges();
    }

}
