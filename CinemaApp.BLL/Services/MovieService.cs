using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public sealed class MovieService
{
    private readonly IMovieRepository movieRepository;
    private readonly ISessionRepository sessionRepository;
    private static readonly int[] AllowedAgeLimits = [0, 6, 12, 16, 18];

    public MovieService() : this(new InMemoryMovieRepository(), new InMemorySessionRepository()) { }

    internal MovieService(IMovieRepository movieRepository, ISessionRepository sessionRepository)
    {
        this.movieRepository = movieRepository;
        this.sessionRepository = sessionRepository;
    }

    public IReadOnlyList<MovieDto> GetAll() => movieRepository.GetAll()
        .Select(ToDto)
        .ToList();

    public MovieDto? GetById(int id)
    {
        if (id <= 0) throw new BusinessException("Film Id-si müsbət olmalıdır.");
        var movie = movieRepository.GetById(id);
        return movie is null ? null : ToDto(movie);
    }

    public MovieDto Add(string title, string genre, int durationMinutes, int ageLimit)
    {
        var cleanTitle = title.Trim();
        Validate(cleanTitle, genre, durationMinutes, ageLimit, ignoredMovieId: null);

        return ToDto(movieRepository.Add(new Movie
        {
            Title = cleanTitle,
            Genre = genre.Trim(),
            DurationMinutes = durationMinutes,
            AgeLimit = ageLimit
        }));
    }

    public MovieDto Update(int id, string title, string genre, int durationMinutes, int ageLimit)
    {
        if (id <= 0) throw new BusinessException("Film Id-si müsbət olmalıdır.");
        if (movieRepository.GetById(id) is null)
            throw new BusinessException($"{id} nömrəli film tapılmadı.");

        var cleanTitle = title.Trim();
        Validate(cleanTitle, genre, durationMinutes, ageLimit, ignoredMovieId: id);

        var updated = new Movie
        {
            Id = id,
            Title = cleanTitle,
            Genre = genre.Trim(),
            DurationMinutes = durationMinutes,
            AgeLimit = ageLimit
        };

        movieRepository.Update(updated);
        return ToDto(updated);
    }

    public void Delete(int id)
    {
        if (id <= 0) throw new BusinessException("Film Id-si müsbət olmalıdır.");
        var sessions = sessionRepository.GetByMovieId(id);
        if (sessions.Count > 0)
            throw new BusinessException($"Bu filmin {sessions.Count} seansı var, əvvəlcə onları silin.");
        if (!movieRepository.Delete(id))
            throw new BusinessException($"{id} nömrəli film tapılmadı.");
    }

    public IReadOnlyList<MovieDto> SearchByTitle(string query)
    {
        var cleanQuery = query.Trim();
        if (cleanQuery.Length == 0)
            throw new BusinessException("Axtarış sözü boş ola bilməz.");

        return movieRepository.GetAll()
            .Where(movie => movie.Title.Contains(cleanQuery, StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    private void Validate(string title, string genre, int durationMinutes, int ageLimit, int? ignoredMovieId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new BusinessException("Filmin adı boş ola bilməz.");
        if (string.IsNullOrWhiteSpace(genre))
            throw new BusinessException("Filmin janrı boş ola bilməz.");
        if (movieRepository.GetAll().Any(movie => movie.Id != ignoredMovieId &&
            string.Equals(movie.Title, title, StringComparison.OrdinalIgnoreCase)))
            throw new BusinessException($"'{title}' adlı film artıq var.");
        if (durationMinutes is < 30 or > 300)
            throw new BusinessException("Müddət 30 ilə 300 dəqiqə arasında olmalıdır.");
        if (!AllowedAgeLimits.Contains(ageLimit))
            throw new BusinessException("Yaş həddi 0, 6, 12, 16 və ya 18 olmalıdır.");
    }

    private static MovieDto ToDto(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Genre = movie.Genre,
        DurationMinutes = movie.DurationMinutes,
        AgeLimit = movie.AgeLimit
    };
}
