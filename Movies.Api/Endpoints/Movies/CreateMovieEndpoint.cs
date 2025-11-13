using _03_Movies.Api.Auth;
using _03_Movies.Api.Mapping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OutputCaching;
using Movies.Application.Services;
using Movies.Contracts.Requests;
using Movies.Contracts.Responses;

namespace _03_Movies.Api.Endpoints.Movies
{
    public static class CreateMovieEndpoint
    {
        public const string Name = "CreateMovie";

        public static IEndpointRouteBuilder MapCreateMovie(this IEndpointRouteBuilder app)
        {
            app.MapPost(ApiEndpoints.Movies.Create,
                async (CreateMovieRequest request, IMovieService movieService, 
                IOutputCacheStore outputCacheStore, CancellationToken token) =>
                {
                    var movie = request.MapToMovie();
                    await outputCacheStore.EvictByTagAsync("movies", token);
                    await movieService.CreateAsync(movie, token);
                    var response = movie.MapToResponse();

                    return TypedResults.CreatedAtRoute(response, GetMovieEndpoint.Name, new { idOrSlug = movie.Id });
                })
                .WithName(Name)
                .Produces<MovieResponse>(StatusCodes.Status201Created)
                .Produces<ValidationFailureResponse>(StatusCodes.Status400BadRequest)
                .RequireAuthorization(AuthConstants.TrustedMemberPolicyName);

            return app;
        }
    }
}
