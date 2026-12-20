using CinemaApp.BLL.Services;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL;

public static class CinemaAppFactory
{
    public static CinemaAppServices Create(StorageType storageType)
    {
        (IMovieRepository Movies, ISessionRepository Sessions, ITicketRepository Tickets) repositories = storageType switch
        {
            StorageType.InMemory => (
                (IMovieRepository)new InMemoryMovieRepository(),
                (ISessionRepository)new InMemorySessionRepository(),
                (ITicketRepository)new InMemoryTicketRepository()),
            StorageType.File => (
                (IMovieRepository)new FileMovieRepository(),
                (ISessionRepository)new FileSessionRepository(),
                (ITicketRepository)new FileTicketRepository()),
            _ => throw new ArgumentOutOfRangeException(nameof(storageType), storageType, "Belə saxlama növü yoxdur.")
        };

        return new CinemaAppServices(
            new MovieService(repositories.Movies, repositories.Sessions),
            new SessionService(repositories.Sessions, repositories.Movies, repositories.Tickets),
            new TicketService(repositories.Tickets, repositories.Sessions, repositories.Movies),
            new ReportService(repositories.Movies, repositories.Sessions, repositories.Tickets));
    }
}
