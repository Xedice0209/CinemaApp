using CinemaApp.BLL.Services;

namespace CinemaApp.BLL;

public sealed class CinemaAppServices
{
    internal CinemaAppServices(
        MovieService movies,
        SessionService sessions,
        TicketService tickets,
        ReportService reports)
    {
        Movies = movies;
        Sessions = sessions;
        Tickets = tickets;
        Reports = reports;
    }

    public MovieService Movies { get; }
    public SessionService Sessions { get; }
    public TicketService Tickets { get; }
    public ReportService Reports { get; }
}
