using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public interface ISessionRepository
{
    IReadOnlyList<Session> GetAll();
    Session? GetById(int id);
    IReadOnlyList<Session> GetByMovieId(int movieId);
    Session Add(Session session);
    bool Update(Session session);
    bool Delete(int id);
}
