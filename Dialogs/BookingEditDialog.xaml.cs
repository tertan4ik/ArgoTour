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
    private Tour? _selectedTour;

    public Booking Model { get; }

    public List<Tour> Tours { get; }
    public List<Hotel> AllHotels { get; }
    public List<Client> Clients { get; }
    public List<Employee> Employees { get; }

    public ObservableCollection<Hotel> FilteredHotels { get; } = new();
    public ObservableCollection<Room> Rooms { get; } = new();

    public Tour? SelectedTour
    {
        get => _selectedTour;
        set
        {
            if (_selectedTour == value) return;
            _selectedTour = value;
            OnPropertyChanged();

            if (_selectedTour != null)
            {
                Model.TourId = _selectedTour.Id;
                FilterHotels();
            }
        }
    }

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
                _ = LoadRoomsAsync(_selectedHotel.Id);
            }
            else
            {
                Rooms.Clear();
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

    private Client? _selectedClient;
    public Client? SelectedClient
    {
        get => _selectedClient;
        set
        {
            _selectedClient = value;
            OnPropertyChanged();
            if (_selectedClient != null) Model.ClientId = _selectedClient.Id;
        }
    }

    private Employee? _selectedEmployee;
    public Employee? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            _selectedEmployee = value;
            OnPropertyChanged();
            if (_selectedEmployee != null) Model.EmployeeId = _selectedEmployee.Id;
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
        AllHotels = hotels;
        Clients = clients;
        Employees = employees;

        // Устанавливаем значения по умолчанию
        if (Model.BookingDate == default) Model.BookingDate = DateTime.Today;

        // Восстанавливаем выбранные значения из модели
        SelectedTour = tours.FirstOrDefault(t => t.Id == model.TourId);
        SelectedClient = clients.FirstOrDefault(c => c.Id == model.ClientId);
        SelectedEmployee = employees.FirstOrDefault(e => e.Id == model.EmployeeId);

        // Инициализируем отели на основе выбранного тура (или показываем все, если тур не выбран)
        FilterHotels();

        // Восстанавливаем выбранный отель и комнату
        var initialHotel = FilteredHotels.FirstOrDefault(h => h.Id == model.HotelId);
        if (initialHotel != null)
        {
            SelectedHotel = initialHotel;
            _ = LoadRoomsAsync(initialHotel.Id);
        }

        DataContext = this;
    }

    private void FilterHotels()
    {
        FilteredHotels.Clear();

        if (SelectedTour == null || string.IsNullOrEmpty(SelectedTour.Country) || string.IsNullOrEmpty(SelectedTour.City))
        {
            // Если тур не выбран или нет страны/города, показываем все отели
            foreach (var hotel in AllHotels)
            {
                FilteredHotels.Add(hotel);
            }
        }
        else
        {
            // Фильтруем отели по стране и городу тура (регистронезависимо)
            foreach (var hotel in AllHotels)
            {
                if (hotel.Country.Equals(SelectedTour.Country, StringComparison.OrdinalIgnoreCase) &&
                    hotel.City.Equals(SelectedTour.City, StringComparison.OrdinalIgnoreCase))
                {
                    FilteredHotels.Add(hotel);
                }
            }
        }

        // Если выбранный отель больше не в списке, сбрасываем его
        if (SelectedHotel != null && !FilteredHotels.Contains(SelectedHotel))
        {
            SelectedHotel = null;
            Rooms.Clear();
        }
    }

    private async Task LoadRoomsAsync(int hotelId)
    {
        try
        {
            var rooms = await _service.GetRoomsByHotelAsync(hotelId);

            Application.Current.Dispatcher.Invoke(() =>
            {
                Rooms.Clear();
                foreach (var room in rooms)
                {
                    Rooms.Add(room);
                }

                // Восстанавливаем выбранную комнату
                SelectedRoom = Rooms.FirstOrDefault(r => r.Id == Model.RoomId);
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки номеров: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // Валидация
        if (SelectedTour == null)
        {
            MessageBox.Show("Выберите тур.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (SelectedHotel == null)
        {
            MessageBox.Show("Выберите отель.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (SelectedRoom == null)
        {
            MessageBox.Show("Выберите номер.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (SelectedClient == null)
        {
            MessageBox.Show("Выберите клиента.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (SelectedEmployee == null)
        {
            MessageBox.Show("Выберите сотрудника.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Проверяем, что отель соответствует туру по стране и городу
        if (!SelectedHotel.Country.Equals(SelectedTour.Country, StringComparison.OrdinalIgnoreCase) ||
            !SelectedHotel.City.Equals(SelectedTour.City, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Отель должен находиться в той же стране и городе, что и выбранный тур.",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Сохраняем данные в модель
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