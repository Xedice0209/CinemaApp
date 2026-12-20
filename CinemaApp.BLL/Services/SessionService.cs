using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public sealed class SessionService
{
    private readonly ISessionRepository sessionRepository;
    private readonly IMovieRepository movieRepository;
    private readonly ITicketRepository ticketRepository;
    public SessionService() : this(
        new InMemorySessionRepository(),
        new InMemoryMovieRepository(),
        new InMemoryTicketRepository())
    {
    }

    internal SessionService(
        ISessionRepository sessionRepository,
        IMovieRepository movieRepository,
        ITicketRepository ticketRepository)
    {
        this.sessionRepository = sessionRepository;
        this.movieRepository = movieRepository;
        this.ticketRepository = ticketRepository;
    }

    public IReadOnlyList<SessionDto> GetAll() => sessionRepository.GetAll()
        .Select(ToDto)
        .ToList();

    public IReadOnlyList<SessionDto> GetToday(DateTime? today = null)
    {
        var date = (today ?? DateTime.Now).Date;
        return sessionRepository.GetAll()
            .Where(session => session.StartTime.Date == date)
            .Select(ToDto)
            .ToList();
    }

    public SessionDto? GetById(int id)
    {
        if (id <= 0) throw new BusinessException("Seans Id-si müsbət olmalıdır.");
        var session = sessionRepository.GetById(id);
        return session is null ? null : ToDto(session);
    }

    public SessionDto Add(int movieId, int hall, DateTime startTime, decimal price)
    {
        var movie = GetMovie(movieId);
        Validate(hall, startTime, price);
        ValidateNoConflict(movieId, hall, startTime, movie.DurationMinutes, ignoredSessionId: null);

        return ToDto(sessionRepository.Add(new Session
        {
            MovieId = movieId,
            Hall = hall,
            StartTime = startTime,
            Price = price
        }));
    }

    public SessionDto Update(int id, int movieId, int hall, DateTime startTime, decimal price)
    {
        if (id <= 0) throw new BusinessException("Seans Id-si müsbət olmalıdır.");
        var existingSession = sessionRepository.GetById(id)
    ?? throw new BusinessException($"{id} nömrəli seans tapılmadı.");

        var soldTickets = ticketRepository.GetBySessionId(id);

        if (soldTickets.Count > 0 &&
            (movieId != existingSession.MovieId || hall != existingSession.Hall))
        {
            throw new BusinessException(
                $"Bu seansa {soldTickets.Count} bilet satılıb; filmi və zalı dəyişmək olmaz.");
        }
        var movie = GetMovie(movieId);
        Validate(hall, startTime, price);
        ValidateNoConflict(movieId, hall, startTime, movie.DurationMinutes, ignoredSessionId: id);

        var updated = new Session
        {
            Id = id,
            MovieId = movieId,
            Hall = hall,
            StartTime = startTime,
            Price = price
        };
        sessionRepository.Update(updated);
        return ToDto(updated);
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new BusinessException("Seans Id-si müsbət olmalıdır.");

        var soldTickets = ticketRepository.GetBySessionId(id);

        if (soldTickets.Count > 0)
            throw new BusinessException($"Bu seansa {soldTickets.Count} bilet satılıb.");

        if (!sessionRepository.Delete(id))
            throw new BusinessException($"{id} nömrəli seans tapılmadı.");
    }
        


    private Movie GetMovie(int movieId)
    {
        if (movieId <= 0) throw new BusinessException($"{movieId} nömrəli film tapılmadı.");
        return movieRepository.GetById(movieId)
            ?? throw new BusinessException($"{movieId} nömrəli film tapılmadı.");
    }

    private static void Validate(int hall, DateTime startTime, decimal price)
    {
        if (hall is < 1 or > 3)
            throw new BusinessException("Belə zal yoxdur. Zal 1, 2 və ya 3 ola bilər.");
        if (price <= 0)
            throw new BusinessException("Qiymət 0-dan böyük olmalıdır.");
        if (startTime < DateTime.Now)
            throw new BusinessException("Seans keçmiş vaxtda ola bilməz.");
    }

    private void ValidateNoConflict(int movieId, int hall, DateTime startTime, int durationMinutes, int? ignoredSessionId)
    {
        var proposedEnd = startTime.AddMinutes(durationMinutes + 15);
        var conflict = sessionRepository.GetAll()
            .Where(session => session.Id != ignoredSessionId && session.Hall == hall)
            .Select(session => new
            {
                Session = session,
                Movie = movieRepository.GetById(session.MovieId)
            })
            .Where(item => item.Movie is not null)
            .FirstOrDefault(item =>
            {
                var existingEnd = item.Session.StartTime.AddMinutes(item.Movie!.DurationMinutes + 15);
                return startTime < existingEnd && item.Session.StartTime < proposedEnd;
            });

        if (conflict is not null)
        {
            var existingEnd = conflict.Session.StartTime.AddMinutes(conflict.Movie!.DurationMinutes);
            throw new BusinessException(
                $"Zal {hall} bu vaxtda məşğuldur: {conflict.Session.StartTime:HH:mm}–{existingEnd:HH:mm} '{conflict.Movie.Title}'.");
        }
    }

    private SessionDto ToDto(Session session)
    {
        var movie = movieRepository.GetById(session.MovieId)
            ?? throw new InvalidOperationException($"{session.MovieId} nömrəli seansın filmi tapılmadı.");

        return new SessionDto
        {
            Id = session.Id,
            MovieId = session.MovieId,
            MovieTitle = movie.Title,
            Hall = session.Hall,
            StartTime = session.StartTime,
            EndTime = session.StartTime.AddMinutes(movie.DurationMinutes),
            Price = session.Price
        };
    }
}
