namespace GameStore.Api.Dtos;

// Duplicate definition removed or renamed to avoid conflicts.
// If you need a different DTO, rename the record below:
public record class GameSummaryDto(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);