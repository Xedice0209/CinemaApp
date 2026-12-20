namespace CinemaApp.BLL.DTOs;

public sealed class TicketDto
{
    public int Id { get; init; }
    public int SessionId { get; init; }
    public int Row { get; init; }
    public int Seat { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public DateTime SoldAt { get; init; }
}