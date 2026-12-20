using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public sealed class InMemoryMovieRepository : IMovieRepository
{
    private static readonly List<Movie> Movies = [];

    public IReadOnlyList<Movie> GetAll() => Movies
        .OrderBy(movie => movie.Id)
        .Select(Clone)
        .ToList();

    public Movie? GetById(int id)
    {
        var movie = Movies.FirstOrDefault(item => item.Id == id);
        return movie is null ? null : Clone(movie);
    }

    public Movie Add(Movie movie)
    {
        var saved = Clone(movie);
        saved.Id = Movies.Count == 0 ? 1 : Movies.Max(item => item.Id) + 1;
        Movies.Add(saved);
        return Clone(saved);
    }

    public bool Update(Movie movie)
    {
        var index = Movies.FindIndex(item => item.Id == movie.Id);
        if (index < 0) return false;

        Movies[index] = Clone(movie);
        return true;
    }

    public bool Delete(int id)
    {
        var movie = Movies.FirstOrDefault(item => item.Id == id);
        return movie is not null && Movies.Remove(movie);
    }

    private static Movie Clone(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Genre = movie.Genre,
        DurationMinutes = movie.DurationMinutes,
        AgeLimit = movie.AgeLimit
    };
}
