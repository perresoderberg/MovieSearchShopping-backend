using MB.Application.Features.Auth;
using MB.Application.Features.Cart;
using MB.Application.Features.Genres;
using MB.Application.Features.Movies.Cast;
using MB.Application.Features.Movies.Details;
using MB.Application.Features.Movies.List;
using MB.Application.Features.Movies.Reviews;
using MB.Application.Features.Movies.Search;
using MB.Application.Features.People.Images;
using MB.Application.Features.People.List;
using MB.Application.Features.People.Movies;
using MB.Application.Features.Profile;
using MB.Application.Features.Reviews.ByMovie;
using MB.Application.Features.Reviews.Details;
using MB.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MB.Application;

public static class ApplicationDI
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMovieSearchService, SearchMoviesService>();
        services.AddScoped<IMovieDetailsService, MovieDetailsService>();
        services.AddScoped<IMovieCastService, MovieCastService>();
        services.AddScoped<IMoviesListService, MoviesListService>();
        services.AddScoped<IPersonMoviesService, PersonMoviesService>();
        services.AddScoped<IPersonImagesService, PersonImagesService>();
        services.AddScoped<IPeopleListService, PeopleListService>();
        services.AddScoped<IMovieReviewsService, MovieReviewsService>();
        services.AddScoped<IReviewDetailsService, ReviewDetailsService>();
        services.AddScoped<IReviewsByMovieService, ReviewsByMovieService>();
        services.AddScoped<IGenresListService, GenresListService>();
        services.AddScoped<ILocalAuthService, LocalAuthService>();
        services.AddScoped<IExternalAuthService, ExternalAuthService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}
