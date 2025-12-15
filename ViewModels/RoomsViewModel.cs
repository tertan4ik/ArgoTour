using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArgoTour.Wpf.Entities;
using ArgoTour.Wpf.Services;
using ArgoTour.Wpf.Dialogs;

namespace ArgoTour.Wpf.ViewModels;

public partial class RoomsViewModel : ObservableObject
{
    private readonly RoomService _service;

    public ObservableCollection<Room> Rooms { get; } = new();
    public ICollectionView RoomsView { get; }

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private Room? selectedRoom;

    public bool HasSelection => SelectedRoom != null;

    public RoomsViewModel(RoomService service)
    {
        _service = service;

        RoomsView = CollectionViewSource.GetDefaultView(Rooms);
        RoomsView.Filter = FilterRoom;

        LoadCommand.Execute(null);
    }

    partial void OnSelectedRoomChanged(Room? value) => OnPropertyChanged(nameof(HasSelection));
    partial void OnSearchTextChanged(string value) => RoomsView.Refresh();

    private bool FilterRoom(object obj)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim().ToLowerInvariant();
        if (obj is not Room r) return false;

        return r.HotelId.ToString().Contains(q)
            || (r.RoomNumber ?? "").ToLowerInvariant().Contains(q)
            || r.Seats.ToString().Contains(q)
            || r.PricePerNight.ToString().ToLowerInvariant().Contains(q);
    }

    [RelayCommand]
    private async Task Load()
    {
        Rooms.Clear();
        var list = await _service.GetAllAsync();
        foreach (var r in list) Rooms.Add(r);
        RoomsView.Refresh();
    }

    [RelayCommand]
    private async Task Add()
    {
        var hotels = await _service.GetHotelsAsync();
        if (hotels.Count == 0) return;

        var model = new Room { HotelId = hotels[0].Id, Seats = 2 };
        var dlg = new RoomEditDialog(model, hotels);
        if (dlg.ShowDialog() == true)
        {
            await _service.AddAsync(model);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedRoom == null) return;

        var hotels = await _service.GetHotelsAsync();
        var copy = new Room
        {
            Id = SelectedRoom.Id,
            HotelId = SelectedRoom.HotelId,
            RoomNumber = SelectedRoom.RoomNumber,
            Seats = SelectedRoom.Seats,
            PricePerNight = SelectedRoom.PricePerNight
        };

        var dlg = new RoomEditDialog(copy, hotels);
        if (dlg.ShowDialog() == true)
        {
            SelectedRoom.HotelId = copy.HotelId;
            SelectedRoom.RoomNumber = copy.RoomNumber;
            SelectedRoom.Seats = copy.Seats;
            SelectedRoom.PricePerNight = copy.PricePerNight;

            await _service.UpdateAsync(SelectedRoom);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedRoom == null) return;
        await _service.DeleteAsync(SelectedRoom);
        await Load();
    }
}
