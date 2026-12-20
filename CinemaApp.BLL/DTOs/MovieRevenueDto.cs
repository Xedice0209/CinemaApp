namespace CinemaApp.BLL.DTOs;

public sealed class MovieRevenueDto
{
    public int MovieId { get; init; }
    public string MovieTitle { get; init; } = string.Empty;
    public int TicketCount { get; init; }
    public decimal Revenue { get; init; }
}
