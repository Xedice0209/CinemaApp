using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public sealed class FileMovieRepository : IMovieRepository
{
    private const string FileName = "movies.txt";

    public IReadOnlyList<Movie> GetAll() => ReadAll().OrderBy(movie => movie.Id).ToList();

    public Movie? GetById(int id) => ReadAll().FirstOrDefault(movie => movie.Id == id);

    public Movie Add(Movie movie)
    {
        var movies = ReadAll();
        var saved = Clone(movie);
        saved.Id = movies.Count == 0 ? 1 : movies.Max(item => item.Id) + 1;
        movies.Add(saved);
        SaveAll(movies);
        return Clone(saved);
    }

    public bool Update(Movie movie)
    {
        var movies = ReadAll();
        var index = movies.FindIndex(item => item.Id == movie.Id);
        if (index < 0) return false;
        movies[index] = Clone(movie);
        SaveAll(movies);
        return true;
    }

    public bool Delete(int id)
    {
        var movies = ReadAll();
        var removed = movies.RemoveAll(item => item.Id == id) > 0;
        if (removed) SaveAll(movies);
        return removed;
    }

    private static List<Movie> ReadAll() => FileStorage.Read(FileName)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(line =>
        {
            var fields = line.Split('|');
            if (fields.Length != 5) throw new FormatException($"movies.txt faylında sətir düzgün deyil: {line}");
            return new Movie
            {
                Id = int.Parse(fields[0]), Title = fields[1], Genre = fields[2],
                DurationMinutes = int.Parse(fields[3]), AgeLimit = int.Parse(fields[4])
            };
        }).ToList();

    private static void SaveAll(IEnumerable<Movie> movies) => FileStorage.Write(FileName,
        movies.Select(movie => $"{movie.Id}|{movie.Title}|{movie.Genre}|{movie.DurationMinutes}|{movie.AgeLimit}"));

    private static Movie Clone(Movie movie) => new()
    {
        Id = movie.Id, Title = movie.Title, Genre = movie.Genre,
        DurationMinutes = movie.DurationMinutes, AgeLimit = movie.AgeLimit
    };
}
