using MB.Application.Features.Auth;
using MB.Application.Features.Cart;
using MB.Application.Features.Genres;
using MB.Application.Features.Movies;
using MB.Application.Features.People;
using MB.Application.Features.Profile;
using MB.Application.Features.Reviews;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MB.Application;

public static class ApplicationDI
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMovieApplicationService, MovieApplicationService>();
        services.AddScoped<IMovieQueryService, MovieQueryService>();
        services.AddScoped<IMovieCommandService, MovieCommandService>();

        services.AddScoped<IPersonApplicationService, PersonApplicationService>();
        services.AddScoped<IPersonQueryService, PersonQueryService>();
        services.AddScoped<IPersonCommandService, PersonCommandService>();

        services.AddScoped<IReviewsByMovieService, ReviewsByMovieService>();
        services.AddScoped<IReviewDetailsService, ReviewDetailsService>();
        services.AddScoped<IGenresListService, GenresListService>();
        services.AddScoped<ILocalAuthService, LocalAuthService>();
        services.AddScoped<IExternalAuthService, ExternalAuthService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}
