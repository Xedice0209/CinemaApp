namespace CinemaApp.BLL.DTOs;

public sealed class SessionDto
{
    public int Id { get; init; }
    public int MovieId { get; init; }
    public string MovieTitle { get; init; } = string.Empty;
    public int Hall { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public decimal Price { get; init; }
}
