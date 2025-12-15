using System.Windows;
using Microsoft.EntityFrameworkCore;
using ArgoTour.Wpf.Data;
using ArgoTour.Wpf.Services;
using ArgoTour.Wpf.Views;
using ArgoTour.Wpf.ViewModels;

namespace ArgoTour.Wpf;

public partial class MainWindow : Window
{
    private readonly AppDbContext _db;

    private readonly TourService _tourService;
    private readonly HotelService _hotelService;
    private readonly RoomService _roomService;
    private readonly ClientService _clientService;
    private readonly EmployeeService _employeeService;
    private readonly BookingService _bookingService;

    public MainWindow()
    {
        InitializeComponent();

        _db = new AppDbContext();
        _db.Database.Migrate();          // ← АВТООБНОВЛЕНИЕ БД
        DbSeeder.Seed(_db);

        _tourService = new TourService(_db);
        _hotelService = new HotelService(_db);
        _roomService = new RoomService(_db);
        _clientService = new ClientService(_db);
        _employeeService = new EmployeeService(_db);
        _bookingService = new BookingService(_db);

        ShowTours();
    }

    private void ShowTours() =>
        MainContent.Content = new ToursView { DataContext = new ToursViewModel(_tourService) };

    private void ShowHotels() =>
        MainContent.Content = new HotelsView { DataContext = new HotelsViewModel(_hotelService) };

    private void ShowRooms() =>
        MainContent.Content = new RoomsView { DataContext = new RoomsViewModel(_roomService) };

    private void ShowClients() =>
        MainContent.Content = new ClientsView { DataContext = new ClientsViewModel(_clientService) };

    private void ShowEmployees() =>
        MainContent.Content = new EmployeesView { DataContext = new EmployeesViewModel(_employeeService) };

    private void ShowBookings() =>
        MainContent.Content = new BookingsView { DataContext = new BookingsViewModel(_bookingService) };

    private void BtnTours_Click(object sender, RoutedEventArgs e) => ShowTours();
    private void BtnHotels_Click(object sender, RoutedEventArgs e) => ShowHotels();
    private void BtnRooms_Click(object sender, RoutedEventArgs e) => ShowRooms();
    private void BtnClients_Click(object sender, RoutedEventArgs e) => ShowClients();
    private void BtnEmployees_Click(object sender, RoutedEventArgs e) => ShowEmployees();
    private void BtnBookings_Click(object sender, RoutedEventArgs e) => ShowBookings();
}
