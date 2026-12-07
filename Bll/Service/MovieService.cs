
using AutoMapper;
using Bll.DTO;
using DLL.Repository;
using Domain.Models;

namespace Bll.Service
{
    public class MovieService(IMovieRepository _movieRepository, IMapper _mapper) : IMovieService
    {
        public async Task<List<MovieDto>> GetAllMoviesAsync() =>
            _mapper.Map<List<MovieDto>>(await _movieRepository.GetAllAsync());

        public async Task<MovieDto?> GetMovieByIdAsync(int id) =>
            _mapper.Map<MovieDto>(await _movieRepository.GetByIdAsync(id));

        public async Task AddMovieAsync(Movie movie)
        {
            await _movieRepository.CreateAsync(movie);
            await _movieRepository.SaveChangesAsync();
        }

        public async Task<List<MovieDto>> GetPublishedMoviesAsync()
        {
            var movies = await _movieRepository.GetPublishedMoviesAsync();
            return _mapper.Map<List<MovieDto>>(movies);
        }

        public async Task<MovieDto?> GetPublishedMovieByIdAsync(int id)
        {
            var movie = await _movieRepository.GetPublishedByIdAsync(id);
            return _mapper.Map<MovieDto?>(movie);
        }

        public async Task<List<MovieDto>> SearchPublishedMoviesAsync(
            MovieSearchField field,
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new List<MovieDto>();

            value = value.ToLower();

            var movies = await _movieRepository.GetPublishedMoviesAsync();

            var result = movies.Where(m => field switch
            {
                MovieSearchField.Name => m.Name.ToLower().Contains(value),
                MovieSearchField.Genre => m.Genre.ToLower().Contains(value),
                MovieSearchField.Director => m.Director.ToLower().Contains(value),
                MovieSearchField.Year => m.ReleaseYear.ToString().Contains(value),
                MovieSearchField.Country => m.Country.ToLower().Contains(value),
                MovieSearchField.Keyword => m.Keyword.ToLower().Contains(value),
                _ => false
            }).ToList();

            return _mapper.Map<List<MovieDto>>(result);
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            await _movieRepository.UpdateMovieAsync(movie);
            await _movieRepository.SaveChangesAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            await _movieRepository.DeleteByIdAsync(id);
            await _movieRepository.SaveChangesAsync();
        }

        public async Task PublishMovieAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
                return;

            movie.IsPublished = true;
            await _movieRepository.SaveChangesAsync();
        }

        public async Task UnpublishMovieAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
                return;

            movie.IsPublished = false;
            await _movieRepository.SaveChangesAsync();
        }
    }
}
