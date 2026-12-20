using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public sealed class InMemorySessionRepository : ISessionRepository
{
    private static readonly List<Session> Sessions = [];

    public IReadOnlyList<Session> GetAll() => Sessions
        .OrderBy(session => session.StartTime)
        .Select(Clone)
        .ToList();

    public Session? GetById(int id)
    {
        var session = Sessions.FirstOrDefault(item => item.Id == id);
        return session is null ? null : Clone(session);
    }

    public IReadOnlyList<Session> GetByMovieId(int movieId) => Sessions
        .Where(session => session.MovieId == movieId)
        .Select(Clone)
        .ToList();

    public Session Add(Session session)
    {
        var saved = Clone(session);
        saved.Id = Sessions.Count == 0 ? 1 : Sessions.Max(item => item.Id) + 1;
        Sessions.Add(saved);
        return Clone(saved);
    }

    public bool Update(Session session)
    {
        var index = Sessions.FindIndex(item => item.Id == session.Id);
        if (index < 0) return false;

        Sessions[index] = Clone(session);
        return true;
    }

    public bool Delete(int id)
    {
        var session = Sessions.FirstOrDefault(item => item.Id == id);
        return session is not null && Sessions.Remove(session);
    }

    private static Session Clone(Session session) => new()
    {
        Id = session.Id,
        MovieId = session.MovieId,
        Hall = session.Hall,
        StartTime = session.StartTime,
        Price = session.Price
    };
}
