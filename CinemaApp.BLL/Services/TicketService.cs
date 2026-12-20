using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public sealed class TicketService
{
    private readonly ITicketRepository ticketRepository;
    private readonly ISessionRepository sessionRepository;
    private readonly IMovieRepository movieRepository;

    public TicketService() : this(
        new InMemoryTicketRepository(),
        new InMemorySessionRepository(),
        new InMemoryMovieRepository())
    {
    }

    internal TicketService(
        ITicketRepository ticketRepository,
        ISessionRepository sessionRepository,
        IMovieRepository movieRepository)
    {
        this.ticketRepository = ticketRepository;
        this.sessionRepository = sessionRepository;
        this.movieRepository = movieRepository;
    }

    public IReadOnlyList<TicketDto> GetTicketsForSession(int sessionId)
    {
        GetSession(sessionId);

        return ticketRepository.GetBySessionId(sessionId)
            .Select(ToDto)
            .ToList();
    }

    public TicketDto SellTicket(
        int sessionId,
        int row,
        int seat,
        string customerName,
        int customerAge)
    {
        var session = GetSession(sessionId);
        var movie = movieRepository.GetById(session.MovieId)
            ?? throw new BusinessException("Seansın filmi tapılmadı.");

        if (session.StartTime <= DateTime.Now)
            throw new BusinessException("Seans artıq başlayıb.");

        if (row is < 1 or > 5 || seat is < 1 or > 8)
            throw new BusinessException("Sıra 1–5, yer 1–8 arasında olmalıdır.");

        var alreadySold = ticketRepository.GetBySessionId(sessionId)
            .Any(ticket => ticket.Row == row && ticket.Seat == seat);

        if (alreadySold)
            throw new BusinessException($"Sıra {row}, yer {seat} artıq satılıb.");

        if (customerAge < movie.AgeLimit)
            throw new BusinessException($"Bu film {movie.AgeLimit}+ yaş üçündür.");

        if (string.IsNullOrWhiteSpace(customerName))
            throw new BusinessException("Müştərinin adı boş ola bilməz.");

        var ticket = ticketRepository.Add(new Ticket
        {
            SessionId = sessionId,
            Row = row,
            Seat = seat,
            CustomerName = customerName.Trim(),
            Price = session.Price,
            SoldAt = DateTime.Now
        });

        return ToDto(ticket);
    }

    public void ReturnTicket(int ticketId)
    {
        var ticket = ticketRepository.GetById(ticketId)
            ?? throw new BusinessException($"{ticketId} nömrəli bilet tapılmadı.");

        var session = GetSession(ticket.SessionId);

        if (session.StartTime - DateTime.Now < TimeSpan.FromMinutes(60))
            throw new BusinessException(
                "Seansa 60 dəqiqədən az qalıb, bilet qaytarıla bilməz.");

        ticketRepository.Delete(ticketId);
    }

    private Session GetSession(int sessionId)
    {
        if (sessionId <= 0)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı.");

        return sessionRepository.GetById(sessionId)
            ?? throw new BusinessException($"{sessionId} nömrəli seans tapılmadı.");
    }

    private static TicketDto ToDto(Ticket ticket) => new()
    {
        Id = ticket.Id,
        SessionId = ticket.SessionId,
        Row = ticket.Row,
        Seat = ticket.Seat,
        CustomerName = ticket.CustomerName,
        Price = ticket.Price,
        SoldAt = ticket.SoldAt
    };
}
