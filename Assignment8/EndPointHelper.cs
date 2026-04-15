using RazorPagesMovie.Data;
using RazorPagesMovie.Models;

namespace Assignment8
{
    public static class EndPointHelper
    {
        public static void MapMovieEndpoints(WebApplication app)
        {
            app.MapGet("/movies", GetAllMovies);
            app.MapGet("/movies/{id}", GetMovieByID);
            app.MapPost("/movies", AddMovie);
            app.MapPut("/movies/{id}", UpdateMovie);
            app.MapDelete("/movies/{id}", DeleteMovie);
        }

        public static async Task<IResult> GetAllMovies(IMovieRepo repo)
        {
            try
            {
                var movies = await repo.GetAllAsync();
                return Results.Ok(movies);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        }

        public static async Task<IResult> GetMovieByID(int id, IMovieRepo repo)
        {
            try
            {
                var movie = await repo.GetByIdAsync(id);

                if (movie == null)
                    return Results.NotFound();

                return Results.Ok(movie);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        }

        public static async Task<IResult> AddMovie(Movie movie, IMovieRepo repo)
        {
            try
            {
                await repo.AddAsync(movie);
                return Results.Created($"/movies/{movie.Id}", movie);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        }

        public static async Task<IResult> UpdateMovie(int id, Movie updatedMovie, IMovieRepo repo)
        {
            try
            {
                var existingMovie = await repo.GetByIdAsync(id);

                if (existingMovie == null)
                    return Results.NotFound();

                existingMovie.Title = updatedMovie.Title;
                existingMovie.ReleaseDate = updatedMovie.ReleaseDate;
                existingMovie.Price = updatedMovie.Price;
                existingMovie.Genre = updatedMovie.Genre;
                existingMovie.Rank = updatedMovie.Rank;
                existingMovie.ImageUri = updatedMovie.ImageUri;

                await repo.UpdateAsync(existingMovie);
                return Results.NoContent();
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        }

        public static async Task<IResult> DeleteMovie(int id, IMovieRepo repo)
        {
            try
            {
                var movie = await repo.GetByIdAsync(id);

                if (movie == null)
                    return Results.NotFound();

                await repo.DeleteAsync(movie);
                return Results.NoContent();
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        }
    }
}