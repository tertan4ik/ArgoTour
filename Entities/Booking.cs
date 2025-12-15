namespace ArgoTour.Wpf.Entities;

public class Booking
{
    public int Id { get; set; }

    public int TourId { get; set; }
    public int HotelId { get; set; }
    public int RoomId { get; set; }
    public int ClientId { get; set; }
    public int EmployeeId { get; set; }

    public DateTime BookingDate { get; set; }

    public int Status { get; set; } // 0=Created,1=Confirmed,2=Cancelled
}
