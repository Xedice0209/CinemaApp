namespace CinemaApp.BLL.DTOs;

public sealed class MovieDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public int DurationMinutes { get; init; }
    public int AgeLimit { get; init; }
}
