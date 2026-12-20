namespace CinemaApp.BLL.DTOs;

public sealed class RevenueReportDto
{
    public IReadOnlyList<MovieRevenueDto> Movies { get; init; } = [];
    public int TotalTicketCount { get; init; }
    public decimal TotalRevenue { get; init; }
}
