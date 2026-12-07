
using DLL.Context;
using DLL.Queries;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repository
{
    public class MovieRepository(AppDbContext context) : IMovieRepository
    {
        public async Task CreateAsync(Movie entity)
        {
            await context.Movies.AddAsync(entity);
        }

        public async Task DeleteAsync(Movie entity)
        {
            context.Movies.Remove(entity);
        }

        public async Task DeleteByIdAsync(int id)
        {
            var movie = await context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie != null)
                context.Movies.Remove(movie);
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await context.Movies.ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task UpdateAsync(Movie entity, string userId)
        {
            await UpdateMovieAsync(entity);
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            var existingMovie = await context.Movies
                .FirstOrDefaultAsync(m => m.Id == movie.Id);

            if (existingMovie != null)
            {
                existingMovie.Name = movie.Name;
                existingMovie.Description = movie.Description;
                existingMovie.ReleaseYear = movie.ReleaseYear;
                existingMovie.Genre = movie.Genre;
                existingMovie.Director = movie.Director;
                existingMovie.PosterUrl = movie.PosterUrl;
                existingMovie.MovieUrl = movie.MovieUrl;
                existingMovie.Keyword = movie.Keyword;
                existingMovie.Country = movie.Country;
            }
        }

        public async Task<IEnumerable<Movie>> GetPublishedMoviesAsync()
        {
            return await context.Movies
                .Where(m => m.IsPublished)
                .ToListAsync();
        }

        public async Task<Movie?> GetPublishedByIdAsync(int id)
        {
            return await context.Movies
                .FirstOrDefaultAsync(m => m.Id == id && m.IsPublished);
        }

        public List<Movie> SearchByFilter(MovieFilter movieFilter)
        {
            var query = context.Movies.AsQueryable();

            if (movieFilter.Id.HasValue)
                query = query.Where(m => m.Id == movieFilter.Id.Value);

            if (!string.IsNullOrEmpty(movieFilter.Name))
                query = query.Where(m => m.Name.Contains(movieFilter.Name));

            if (!string.IsNullOrEmpty(movieFilter.Genre))
                query = query.Where(m => m.Genre == movieFilter.Genre);

            if (movieFilter.ReleaseYear.HasValue)
                query = query.Where(m => m.ReleaseYear == movieFilter.ReleaseYear.Value);

            if (!string.IsNullOrEmpty(movieFilter.Description))
                query = query.Where(m => m.Description.Contains(movieFilter.Description));

            if (!string.IsNullOrEmpty(movieFilter.Keyword))
                query = query.Where(m => m.Keyword.Contains(movieFilter.Keyword));

            if (!string.IsNullOrEmpty(movieFilter.Country))
                query = query.Where(m => m.Country == movieFilter.Country);

            return query.ToList();
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
