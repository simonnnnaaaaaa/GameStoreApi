using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Entities;
using GameStore.Api.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    //Extension method
    public static WebApplication MapGamesEndpoints(this WebApplication app)
    {

        app.MapGet("/games", async (GameStoreContext dbContext) =>
            await dbContext
                    .Games
                    .Include(g => g.Genre)
                    .Select(g => g.ToGameSummaryDto())
                    .AsNoTracking() // optimization
                    .ToListAsync() // to return Task<List<GameSummaryDto>> instead of just List<GameSummaryDto>
        );

        app.MapGet("/games/{id}", async (int id, GameStoreContext dbContext) =>
        {
            Game? game = await dbContext.Games.FindAsync(id);
            return game is not null ? Results.Ok(game.ToGameDetailsDto()) : Results.NotFound();
        })
        .WithParameterValidation();

        app.MapPost("/games", async (CreateGameDto newGame, GameStoreContext dbContext) =>
        {

            Game game = newGame.ToEntity();

            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/games/{game.Id}", game.ToGameDetailsDto());
        })
        .WithParameterValidation();

        app.MapPut("/games/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }

            dbContext.Entry(existingGame).CurrentValues.SetValues(updatedGame.ToEntity(id));
            await dbContext.SaveChangesAsync();


            return Results.NoContent();
        })
        .WithParameterValidation();

        app.MapDelete("/games/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games
                    .Where(g => g.Id == id)
                    .ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return app;
    }

}