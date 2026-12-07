
using AutoMapper;
using Domain.Models;
using Bll.DTO;
using UI.Contracts;

namespace UI.MapperProfile
{
    public class MovieProfile : Profile
    {
        public MovieProfile()
        {
            CreateMap<Movie, MovieResponse>();
            CreateMap<MovieDto, Movie>();
            CreateMap<MovieDto, MovieResponse>();

            CreateMap<CreateMovieRequest, Movie>();
            CreateMap<UpdateMovieRequest, Movie>();

            CreateMap<CreateMovieCommentRequest, MovieComment>();
            CreateMap<UpdateMovieCommentRequest, MovieComment>();
            CreateMap<MovieComment, MovieCommentResponse>();
        }
    }
}
