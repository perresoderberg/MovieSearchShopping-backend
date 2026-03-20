using System.Text.Json.Serialization;

namespace MB.Infrastructure.External.Tmdb;

internal sealed class TmdbPagedResponse<T>
{
    [JsonPropertyName("page")]
    public int Page { get; init; }

    [JsonPropertyName("total_pages")]
    public int TotalPages { get; init; }

    [JsonPropertyName("results")]
    public List<T> Results { get; init; } = [];
}

internal sealed class TmdbSearchMovie
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; init; }

    [JsonPropertyName("vote_count")]
    public int? VoteCount { get; init; }

    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; init; }

    [JsonPropertyName("vote_average")]
    public decimal? VoteAverage { get; init; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }
}

internal sealed class TmdbGenre
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}

internal sealed class TmdbProductionCountry
{
    [JsonPropertyName("iso_3166_1")]
    public string? Iso3166_1 { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}

internal sealed class TmdbMovieDetails
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; init; }

    [JsonPropertyName("runtime")]
    public int? Runtime { get; init; }

    [JsonPropertyName("tagline")]
    public string? Tagline { get; init; }

    [JsonPropertyName("vote_average")]
    public decimal? VoteAverage { get; init; }

    [JsonPropertyName("vote_count")]
    public int? VoteCount { get; init; }

    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; init; }

    [JsonPropertyName("budget")]
    public long? Budget { get; init; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("revenue")]
    public long? Revenue { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("genres")]
    public List<TmdbGenre> Genres { get; init; } = [];

    [JsonPropertyName("imdb_id")]
    public string? ImdbId { get; init; }

    [JsonPropertyName("production_countries")]
    public List<TmdbProductionCountry> ProductionCountries { get; init; } = [];
}

internal sealed class TmdbCreditsResponse
{
    [JsonPropertyName("cast")]
    public List<TmdbCastMember> Cast { get; init; } = [];

    [JsonPropertyName("crew")]
    public List<TmdbCrewMember> Crew { get; init; } = [];
}
internal sealed class TmdbCrewMember
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("gender")]
    public int Gender { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    [JsonPropertyName("credit_id")]
    public string? CreditId { get; init; }

    [JsonPropertyName("known_for_department")]
    public string? Department { get; init; }
    
    [JsonPropertyName("job")]
    public string? Job { get; init; } 
}
internal sealed class TmdbCastMember
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("gender")]
    public int Gender { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    [JsonPropertyName("character")]
    public string? Character { get; init; }

    [JsonPropertyName("credit_id")]
    public string? CreditId { get; init; }

    [JsonPropertyName("known_for_department")]
    public string? Department { get; init; }
}

internal sealed class TmdbPersonDetails
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("gender")]
    public int Gender { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    [JsonPropertyName("biography")]
    public string? Biography { get; init; }

    [JsonPropertyName("birthday")]
    public string? Birthday { get; init; }

    [JsonPropertyName("deathday")]
    public string? Deathday { get; init; }

    [JsonPropertyName("imdb_id")]
    public string? ImdbId { get; init; }


    [JsonPropertyName("known_for_department")]
    public string? Department { get; init; }

    [JsonPropertyName("place_of_birth")]
    public string? PlaceOfBirth { get; init; }
}

internal sealed class TmdbPersonMovieCredits
{
    [JsonPropertyName("cast")]
    public List<TmdbMovieDetails> Cast { get; init; } = [];
}

internal sealed class TmdbPersonImages
{
    [JsonPropertyName("profiles")]
    public List<TmdbPersonImage> Profiles { get; init; } = [];
}

internal sealed class TmdbPersonImage
{
    [JsonPropertyName("height")]
    public int Height { get; init; }

    [JsonPropertyName("width")]
    public int Width { get; init; }

    [JsonPropertyName("file_path")]
    public string? FilePath { get; init; }
}

internal sealed class TmdbMovieReviews
{
    [JsonPropertyName("results")]
    public List<TmdbMovieReview> Results { get; init; } = [];
}

internal sealed class TmdbMovieReview
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("author")]
    public string? Author { get; init; }

    [JsonPropertyName("author_details")]
    public TmdbAuthorDetails? AuthorDetails { get; init; }

    [JsonPropertyName("content")]
    public string? Content { get; init; }
}

internal sealed class TmdbReviewDetails
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("author_details")]
    public TmdbAuthorDetails? AuthorDetails { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }
}

internal sealed class TmdbAuthorDetails
{
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonPropertyName("avatar_path")]
    public string? AvatarPath { get; init; }

    [JsonPropertyName("rating")]
    public decimal? Rating { get; init; }
}
