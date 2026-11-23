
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

            CreateMap<MovieDto, Movie>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore());


            CreateMap<MovieDto, MovieResponse>();

            CreateMap<CreateMovieRequest, Movie>();
            CreateMap<UpdateMovieRequest, Movie>();

            CreateMap<CreateMovieCommentRequest, MovieComment>();
            CreateMap<UpdateMovieCommentRequest, MovieComment>();
            CreateMap<MovieComment, MovieCommentResponse>();


        }
    }
}
