using DLL.Queries;
using Domain.Models;

namespace DLL.Repository
{
    public interface IMovieRepository : IRepository<Movie>
    {
        List<Movie> SearchByFilter(MovieFilter movieFilter);

        Task DeleteByIdAsync(int id);

        Task UpdateMovieAsync(Movie movie);

        Task<IEnumerable<Movie>> GetPublishedMoviesAsync();

        Task<Movie?> GetPublishedByIdAsync(int id);
    }
}