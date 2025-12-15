using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArgoTour.Wpf.Entities;
using ArgoTour.Wpf.Services;
using ArgoTour.Wpf.Dialogs;

namespace ArgoTour.Wpf.ViewModels;

public partial class BookingsViewModel : ObservableObject
{
    private readonly BookingService _service;

    public ObservableCollection<Booking> Bookings { get; } = new();
    public ICollectionView BookingsView { get; }

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private Booking? selectedBooking;

    public bool HasSelection => SelectedBooking != null;

    public BookingsViewModel(BookingService service)
    {
        _service = service;

        BookingsView = CollectionViewSource.GetDefaultView(Bookings);
        BookingsView.Filter = FilterBooking;

        LoadCommand.Execute(null);
    }

    partial void OnSelectedBookingChanged(Booking? value) => OnPropertyChanged(nameof(HasSelection));
    partial void OnSearchTextChanged(string value) => BookingsView.Refresh();

    private bool FilterBooking(object obj)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim().ToLowerInvariant();
        if (obj is not Booking b) return false;

        // фильтруем по любым ID/дате/статусу (без join, чтобы было быстро и просто)
        return b.Id.ToString().Contains(q)
            || b.TourId.ToString().Contains(q)
            || b.HotelId.ToString().Contains(q)
            || b.RoomId.ToString().Contains(q)
            || b.ClientId.ToString().Contains(q)
            || b.EmployeeId.ToString().Contains(q)
            || b.BookingDate.ToString("d").ToLowerInvariant().Contains(q)
            || b.Status.ToString().Contains(q);
    }

    [RelayCommand]
    private async Task Load()
    {
        Bookings.Clear();
        var list = await _service.GetAllAsync();
        foreach (var b in list) Bookings.Add(b);
        BookingsView.Refresh();
    }

    [RelayCommand]
    private async Task Add()
    {
        var tours = await _service.GetToursAsync();
        var hotels = await _service.GetHotelsAsync();
        var clients = await _service.GetClientsAsync();
        var employees = await _service.GetEmployeesAsync();

        if (tours.Count == 0 || hotels.Count == 0 || clients.Count == 0 || employees.Count == 0)
            return;

        var model = new Booking { BookingDate = DateTime.Today, Status = 0 };
        var dlg = new BookingEditDialog(model, _service, tours, hotels, clients, employees);
        if (dlg.ShowDialog() == true)
        {
            await _service.AddAsync(model);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedBooking == null) return;

        var tours = await _service.GetToursAsync();
        var hotels = await _service.GetHotelsAsync();
        var clients = await _service.GetClientsAsync();
        var employees = await _service.GetEmployeesAsync();

        var copy = new Booking
        {
            Id = SelectedBooking.Id,
            TourId = SelectedBooking.TourId,
            HotelId = SelectedBooking.HotelId,
            RoomId = SelectedBooking.RoomId,
            ClientId = SelectedBooking.ClientId,
            EmployeeId = SelectedBooking.EmployeeId,
            BookingDate = SelectedBooking.BookingDate,
            Status = SelectedBooking.Status
        };

        var dlg = new BookingEditDialog(copy, _service, tours, hotels, clients, employees);
        if (dlg.ShowDialog() == true)
        {
            SelectedBooking.TourId = copy.TourId;
            SelectedBooking.HotelId = copy.HotelId;
            SelectedBooking.RoomId = copy.RoomId;
            SelectedBooking.ClientId = copy.ClientId;
            SelectedBooking.EmployeeId = copy.EmployeeId;
            SelectedBooking.BookingDate = copy.BookingDate;
            SelectedBooking.Status = copy.Status;

            await _service.UpdateAsync(SelectedBooking);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedBooking == null) return;
        await _service.DeleteAsync(SelectedBooking);
        await Load();
    }
}
