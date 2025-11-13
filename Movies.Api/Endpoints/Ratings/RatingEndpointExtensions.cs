using _03_Movies.Api.Endpoints.Movies;
using _03_Movies.Api.Endpoints.Ratings;

namespace _03_Movies.Api.Endpoints.Ratings
{
    public static class RatingEndpointExtensions
    {
        public static IEndpointRouteBuilder MapRatingEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapRateMovie();
            app.MapDeleteRating();
            app.MapGetUserRatings();

            return app;
        }
    }
}
