using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public interface ITicketRepository
{
    IReadOnlyList<Ticket> GetAll();
    Ticket? GetById(int id);
    IReadOnlyList<Ticket> GetBySessionId(int sessionId);
    Ticket Add(Ticket ticket);
    bool Delete(int id);
}