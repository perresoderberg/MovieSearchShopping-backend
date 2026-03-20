using MB.Application.Interfaces.Persistence;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;
using Microsoft.EntityFrameworkCore;

namespace MB.Infrastructure.Database;

public class MovieReviewRepository : IMovieReviewRepository
{
    private readonly ApplicationDbContext _context;

    public MovieReviewRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsForMovie(MovieId movieId, CancellationToken ct)
    {
        return await _context.MovieReviews
            .AnyAsync(r => r.MovieId == movieId, ct);
    }

    public async Task UpsertReviewAsync(MovieReview review, CancellationToken ct)
    {
        var exists = await _context.MovieReviews
            .AnyAsync(r => r.Id == review.Id, ct);

        if (exists)
            return;

        _context.MovieReviews.Add(review);
    }
}