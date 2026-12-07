using Bll.DTO;
using Domain.Models;

namespace Bll.Service
{
    public interface IMovieService
    {
        Task<List<MovieDto>> GetAllMoviesAsync();

        Task<MovieDto?> GetMovieByIdAsync(int id);

        Task AddMovieAsync(Movie movie);

        Task<List<MovieDto>> GetPublishedMoviesAsync();

        Task<MovieDto?> GetPublishedMovieByIdAsync(int id);

        Task<List<MovieDto>> SearchPublishedMoviesAsync(
            MovieSearchField field,
            string value);

        Task UpdateMovieAsync(Movie movie);

        Task DeleteMovieAsync(int id);

        Task PublishMovieAsync(int id);

        Task UnpublishMovieAsync(int id);
    }
}