using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public sealed class FileTicketRepository : ITicketRepository
{
    private const string FileName = "tickets.txt";

    public IReadOnlyList<Ticket> GetAll() => ReadAll().OrderBy(ticket => ticket.Id).ToList();

    public Ticket? GetById(int id) => ReadAll().FirstOrDefault(ticket => ticket.Id == id);

    public IReadOnlyList<Ticket> GetBySessionId(int sessionId) => ReadAll()
        .Where(ticket => ticket.SessionId == sessionId)
        .OrderBy(ticket => ticket.Row).ThenBy(ticket => ticket.Seat).ToList();

    public Ticket Add(Ticket ticket)
    {
        var tickets = ReadAll();
        var saved = Clone(ticket);
        saved.Id = tickets.Count == 0 ? 1 : tickets.Max(item => item.Id) + 1;
        tickets.Add(saved);
        SaveAll(tickets);
        return Clone(saved);
    }

    public bool Delete(int id)
    {
        var tickets = ReadAll();
        var removed = tickets.RemoveAll(item => item.Id == id) > 0;
        if (removed) SaveAll(tickets);
        return removed;
    }

    private static List<Ticket> ReadAll() => FileStorage.Read(FileName)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(line =>
        {
            var fields = line.Split('|');
            if (fields.Length != 7) throw new FormatException($"tickets.txt faylında sətir düzgün deyil: {line}");
            return new Ticket
            {
                Id = int.Parse(fields[0]), SessionId = int.Parse(fields[1]),
                Row = int.Parse(fields[2]), Seat = int.Parse(fields[3]), CustomerName = fields[4],
                Price = FileStorage.ParseDecimal(fields[5]), SoldAt = FileStorage.ParseDate(fields[6])
            };
        }).ToList();

    private static void SaveAll(IEnumerable<Ticket> tickets) => FileStorage.Write(FileName,
        tickets.Select(ticket => $"{ticket.Id}|{ticket.SessionId}|{ticket.Row}|{ticket.Seat}|{ticket.CustomerName}|{FileStorage.FormatDecimal(ticket.Price)}|{FileStorage.FormatDate(ticket.SoldAt)}"));

    private static Ticket Clone(Ticket ticket) => new()
    {
        Id = ticket.Id, SessionId = ticket.SessionId, Row = ticket.Row, Seat = ticket.Seat,
        CustomerName = ticket.CustomerName, Price = ticket.Price, SoldAt = ticket.SoldAt
    };
}
