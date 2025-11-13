using _03_Movies.Api.Endpoints.Movies;
using _03_Movies.Api.Endpoints.Ratings;

namespace _03_Movies.Api.Endpoints
{
    public static class EndpointsExtensions
    {
        public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapMovieEndpoints();
            app.MapRatingEndpoints();
            return app;
        }
    }
}
