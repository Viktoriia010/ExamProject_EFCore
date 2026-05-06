using Bookstore.App.Data;
using Bookstore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.App.Repositories;

public class GenreRepository(BookstoreDbContext context)
{
    public ICollection<Genre> GetAllGenres()
    {
        return context.Genres.ToList();
    }

    public void AddGenre(Genre genre)
    {
        context.Genres.Add(genre);
        context.SaveChanges();
    }

    public void DeleteGenreById(int id)
    {
        var genre = context.Genres.FirstOrDefault(g => g.Id == id);
        if (genre != null)
        {
            context.Genres.Remove(genre);
            context.SaveChanges();
        }
    }

    public Genre? GetGenreById(int id)
    {
        return context.Genres.FirstOrDefault(g => g.Id == id);
    }

    public ICollection<Genre> FindGenresByName(string name)
    {
        return context.Genres
            .Where(g => g.Name.Contains(name))
            .ToList();
    }
    public List<Genre> GetGenresByIds(List<int> ids)
    {
        return context.Genres
            .Where(g => ids.Contains(g.Id))
            .ToList();
    }
    public void UpdateGenre(Genre genre)
    {
        context.Genres.Update(genre);
        context.SaveChanges();
    }

}
