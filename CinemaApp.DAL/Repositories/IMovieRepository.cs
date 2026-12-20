using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public interface IMovieRepository
{
    IReadOnlyList<Movie> GetAll();
    Movie? GetById(int id);
    Movie Add(Movie movie);
    bool Update(Movie movie);
    bool Delete(int id);
}
