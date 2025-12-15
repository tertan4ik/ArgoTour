using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using ArgoTour.Wpf.Entities;
using ArgoTour.Wpf.Services;

namespace ArgoTour.Wpf.Dialogs;

public partial class BookingEditDialog : Window, INotifyPropertyChanged
{
    private readonly BookingService _service;

    public Booking Model { get; }

    public List<Tour> Tours { get; }
    public List<Hotel> Hotels { get; }
    public List<Client> Clients { get; }
    public List<Employee> Employees { get; }

    public ObservableCollection<Room> Rooms { get; } = new();

    public Tour? SelectedTour { get; set; }
    public Client? SelectedClient { get; set; }
    public Employee? SelectedEmployee { get; set; }

    private Hotel? _selectedHotel;
    public Hotel? SelectedHotel
    {
        get => _selectedHotel;
        set
        {
            if (_selectedHotel == value) return;
            _selectedHotel = value;
            OnPropertyChanged();

            if (_selectedHotel != null)
            {
                Model.HotelId = _selectedHotel.Id;
                _ = ReloadRoomsAsync(_selectedHotel.Id);
            }
        }
    }

    private Room? _selectedRoom;
    public Room? SelectedRoom
    {
        get => _selectedRoom;
        set
        {
            _selectedRoom = value;
            OnPropertyChanged();
            if (_selectedRoom != null) Model.RoomId = _selectedRoom.Id;
        }
    }

    public BookingEditDialog(
        Booking model,
        BookingService service,
        List<Tour> tours,
        List<Hotel> hotels,
        List<Client> clients,
        List<Employee> employees)
    {
        InitializeComponent();

        Model = model;
        _service = service;

        Tours = tours;
        Hotels = hotels;
        Clients = clients;
        Employees = employees;

        if (Model.BookingDate == default) Model.BookingDate = DateTime.Today;

        SelectedTour = tours.FirstOrDefault(t => t.Id == model.TourId) ?? tours.FirstOrDefault();
        SelectedClient = clients.FirstOrDefault(c => c.Id == model.ClientId) ?? clients.FirstOrDefault();
        SelectedEmployee = employees.FirstOrDefault(e => e.Id == model.EmployeeId) ?? employees.FirstOrDefault();

        SelectedHotel = hotels.FirstOrDefault(h => h.Id == model.HotelId) ?? hotels.FirstOrDefault();

        if (SelectedTour != null) Model.TourId = SelectedTour.Id;
        if (SelectedClient != null) Model.ClientId = SelectedClient.Id;
        if (SelectedEmployee != null) Model.EmployeeId = SelectedEmployee.Id;
        if (SelectedHotel != null) Model.HotelId = SelectedHotel.Id;

        DataContext = this;

        if (SelectedHotel != null)
            _ = ReloadRoomsAsync(SelectedHotel.Id);
    }

    private async Task ReloadRoomsAsync(int hotelId)
    {
        var list = await _service.GetRoomsByHotelAsync(hotelId);

        Application.Current.Dispatcher.Invoke(() =>
        {
            Rooms.Clear();
            foreach (var r in list) Rooms.Add(r);

            SelectedRoom = Rooms.FirstOrDefault(r => r.Id == Model.RoomId) ?? Rooms.FirstOrDefault();
            if (SelectedRoom != null) Model.RoomId = SelectedRoom.Id;
        });
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedTour == null || SelectedHotel == null || SelectedRoom == null || SelectedClient == null || SelectedEmployee == null)
        {
            MessageBox.Show("Заполни все поля (тур/отель/номер/клиент/сотрудник).",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Model.TourId = SelectedTour.Id;
        Model.HotelId = SelectedHotel.Id;
        Model.RoomId = SelectedRoom.Id;
        Model.ClientId = SelectedClient.Id;
        Model.EmployeeId = SelectedEmployee.Id;

        DialogResult = true;
        Close();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
