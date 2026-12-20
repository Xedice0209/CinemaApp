using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public sealed class InMemoryTicketRepository : ITicketRepository
{
    private static readonly List<Ticket> Tickets = [];

    public IReadOnlyList<Ticket> GetAll() => Tickets
        .OrderBy(ticket => ticket.Id)
        .Select(Clone)
        .ToList();

    public Ticket? GetById(int id)
    {
        var ticket = Tickets.FirstOrDefault(item => item.Id == id);
        return ticket is null ? null : Clone(ticket);
    }

    public IReadOnlyList<Ticket> GetBySessionId(int sessionId) => Tickets
        .Where(ticket => ticket.SessionId == sessionId)
        .OrderBy(ticket => ticket.Row)
        .ThenBy(ticket => ticket.Seat)
        .Select(Clone)
        .ToList();

    public Ticket Add(Ticket ticket)
    {
        var saved = Clone(ticket);
        saved.Id = Tickets.Count == 0 ? 1 : Tickets.Max(item => item.Id) + 1;
        Tickets.Add(saved);
        return Clone(saved);
    }

    public bool Delete(int id)
    {
        var ticket = Tickets.FirstOrDefault(item => item.Id == id);
        return ticket is not null && Tickets.Remove(ticket);
    }

    private static Ticket Clone(Ticket ticket) => new()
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