using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public sealed class ReportService
{
    private readonly IMovieRepository movieRepository;
    private readonly ISessionRepository sessionRepository;
    private readonly ITicketRepository ticketRepository;

    internal ReportService(
        IMovieRepository movieRepository,
        ISessionRepository sessionRepository,
        ITicketRepository ticketRepository)
    {
        this.movieRepository = movieRepository;
        this.sessionRepository = sessionRepository;
        this.ticketRepository = ticketRepository;
    }

    public RevenueReportDto GetMovieRevenueReport()
    {
        var movies = movieRepository.GetAll();
        var sessions = sessionRepository.GetAll();
        var tickets = ticketRepository.GetAll();

        var revenueRows = movies.Select(movie =>
        {
            var movieSessionIds = sessions
                .Where(session => session.MovieId == movie.Id)
                .Select(session => session.Id)
                .ToHashSet();
            var movieTickets = tickets.Where(ticket => movieSessionIds.Contains(ticket.SessionId)).ToList();

            return new MovieRevenueDto
            {
                MovieId = movie.Id,
                MovieTitle = movie.Title,
                TicketCount = movieTickets.Count,
                Revenue = movieTickets.Sum(ticket => ticket.Price)
            };
        }).OrderByDescending(row => row.Revenue).ThenBy(row => row.MovieTitle).ToList();

        return new RevenueReportDto
        {
            Movies = revenueRows,
            TotalTicketCount = tickets.Count,
            TotalRevenue = tickets.Sum(ticket => ticket.Price)
        };
    }

    public IReadOnlyList<SessionOccupancyDto> GetSessionOccupancyReport()
    {
        var ticketsBySession = ticketRepository.GetAll()
            .GroupBy(ticket => ticket.SessionId)
            .ToDictionary(group => group.Key, group => group.Count());

        return sessionRepository.GetAll()
            .Select(session =>
            {
                var movie = movieRepository.GetById(session.MovieId)
                    ?? throw new InvalidOperationException($"{session.MovieId} nömrəli seansın filmi tapılmadı.");
                var soldCount = ticketsBySession.GetValueOrDefault(session.Id);

                return new SessionOccupancyDto
                {
                    SessionId = session.Id,
                    MovieTitle = movie.Title,
                    Hall = session.Hall,
                    StartTime = session.StartTime,
                    SoldTicketCount = soldCount,
                    OccupancyPercentage = soldCount / 40m * 100m
                };
            })
            .OrderBy(item => item.StartTime)
            .ToList();
    }
}
