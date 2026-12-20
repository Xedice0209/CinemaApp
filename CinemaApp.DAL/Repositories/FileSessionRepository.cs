using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public sealed class FileSessionRepository : ISessionRepository
{
    private const string FileName = "sessions.txt";

    public IReadOnlyList<Session> GetAll() => ReadAll().OrderBy(session => session.StartTime).ToList();

    public Session? GetById(int id) => ReadAll().FirstOrDefault(session => session.Id == id);

    public IReadOnlyList<Session> GetByMovieId(int movieId) =>
        ReadAll().Where(session => session.MovieId == movieId).ToList();

    public Session Add(Session session)
    {
        var sessions = ReadAll();
        var saved = Clone(session);
        saved.Id = sessions.Count == 0 ? 1 : sessions.Max(item => item.Id) + 1;
        sessions.Add(saved);
        SaveAll(sessions);
        return Clone(saved);
    }

    public bool Update(Session session)
    {
        var sessions = ReadAll();
        var index = sessions.FindIndex(item => item.Id == session.Id);
        if (index < 0) return false;
        sessions[index] = Clone(session);
        SaveAll(sessions);
        return true;
    }

    public bool Delete(int id)
    {
        var sessions = ReadAll();
        var removed = sessions.RemoveAll(item => item.Id == id) > 0;
        if (removed) SaveAll(sessions);
        return removed;
    }

    private static List<Session> ReadAll() => FileStorage.Read(FileName)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(line =>
        {
            var fields = line.Split('|');
            if (fields.Length != 5) throw new FormatException($"sessions.txt faylında sətir düzgün deyil: {line}");
            return new Session
            {
                Id = int.Parse(fields[0]), MovieId = int.Parse(fields[1]), Hall = int.Parse(fields[2]),
                StartTime = FileStorage.ParseDate(fields[3]), Price = FileStorage.ParseDecimal(fields[4])
            };
        }).ToList();

    private static void SaveAll(IEnumerable<Session> sessions) => FileStorage.Write(FileName,
        sessions.Select(session => $"{session.Id}|{session.MovieId}|{session.Hall}|{FileStorage.FormatDate(session.StartTime)}|{FileStorage.FormatDecimal(session.Price)}"));

    private static Session Clone(Session session) => new()
    {
        Id = session.Id, MovieId = session.MovieId, Hall = session.Hall,
        StartTime = session.StartTime, Price = session.Price
    };
}
