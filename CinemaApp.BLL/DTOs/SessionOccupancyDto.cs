namespace CinemaApp.BLL.DTOs;

public sealed class SessionOccupancyDto
{
    public int SessionId { get; init; }
    public string MovieTitle { get; init; } = string.Empty;
    public int Hall { get; init; }
    public DateTime StartTime { get; init; }
    public int SoldTicketCount { get; init; }
    public int Capacity { get; init; } = 40;
    public decimal OccupancyPercentage { get; init; }
}
