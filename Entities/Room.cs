namespace ArgoTour.Wpf.Entities;

public class Room
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Seats { get; set; }
    public decimal PricePerNight { get; set; }
}
