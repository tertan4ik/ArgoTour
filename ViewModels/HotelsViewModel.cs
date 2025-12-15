using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArgoTour.Wpf.Entities;
using ArgoTour.Wpf.Services;
using ArgoTour.Wpf.Dialogs;

namespace ArgoTour.Wpf.ViewModels;

public partial class HotelsViewModel : ObservableObject
{
    private readonly HotelService _service;

    public ObservableCollection<Hotel> Hotels { get; } = new();
    public ICollectionView HotelsView { get; }

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private Hotel? selectedHotel;

    public bool HasSelection => SelectedHotel != null;

    public HotelsViewModel(HotelService service)
    {
        _service = service;

        HotelsView = CollectionViewSource.GetDefaultView(Hotels);
        HotelsView.Filter = FilterHotel;

        LoadCommand.Execute(null);
    }

    partial void OnSelectedHotelChanged(Hotel? value) => OnPropertyChanged(nameof(HasSelection));
    partial void OnSearchTextChanged(string value) => HotelsView.Refresh();

    private bool FilterHotel(object obj)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim().ToLowerInvariant();
        if (obj is not Hotel h) return false;

        return (h.Name ?? "").ToLowerInvariant().Contains(q)
            || (h.Country ?? "").ToLowerInvariant().Contains(q)
            || (h.City ?? "").ToLowerInvariant().Contains(q)
            || (h.Address ?? "").ToLowerInvariant().Contains(q);
    }

    [RelayCommand]
    private async Task Load()
    {
        Hotels.Clear();
        var list = await _service.GetAllAsync();
        foreach (var h in list) Hotels.Add(h);
        HotelsView.Refresh();
    }

    [RelayCommand]
    private async Task Add()
    {
        var model = new Hotel();
        var dlg = new HotelEditDialog(model);
        if (dlg.ShowDialog() == true)
        {
            await _service.AddAsync(model);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedHotel == null) return;

        var copy = new Hotel { Id = SelectedHotel.Id, Name = SelectedHotel.Name, Country = SelectedHotel.Country, City = SelectedHotel.City, Address = SelectedHotel.Address };
        var dlg = new HotelEditDialog(copy);
        if (dlg.ShowDialog() == true)
        {
            SelectedHotel.Name = copy.Name;
            SelectedHotel.Country = copy.Country;
            SelectedHotel.City = copy.City;
            SelectedHotel.Address = copy.Address;

            await _service.UpdateAsync(SelectedHotel);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedHotel == null) return;
        await _service.DeleteAsync(SelectedHotel);
        await Load();
    }
}
