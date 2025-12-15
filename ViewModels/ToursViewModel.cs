using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArgoTour.Wpf.Entities;
using ArgoTour.Wpf.Services;
using ArgoTour.Wpf.Dialogs;

namespace ArgoTour.Wpf.ViewModels;

public partial class ToursViewModel : ObservableObject
{
    private readonly TourService _service;

    public ObservableCollection<Tour> Tours { get; } = new();
    public ICollectionView ToursView { get; }

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private Tour? selectedTour;

    public bool HasSelection => SelectedTour != null;

    public ToursViewModel(TourService service)
    {
        _service = service;

        ToursView = CollectionViewSource.GetDefaultView(Tours);
        ToursView.Filter = FilterTour;

        LoadCommand.Execute(null);
    }

    partial void OnSelectedTourChanged(Tour? value) => OnPropertyChanged(nameof(HasSelection));
    partial void OnSearchTextChanged(string value) => ToursView.Refresh();

    private bool FilterTour(object obj)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim().ToLowerInvariant();
        if (obj is not Tour t) return false;

        return (t.Title ?? "").ToLowerInvariant().Contains(q)
            || (t.Country ?? "").ToLowerInvariant().Contains(q)
            || (t.City ?? "").ToLowerInvariant().Contains(q)
            || (t.Description ?? "").ToLowerInvariant().Contains(q);
    }

    [RelayCommand]
    private async Task Load()
    {
        Tours.Clear();
        var list = await _service.GetAllAsync();
        foreach (var t in list) Tours.Add(t);
        ToursView.Refresh();
    }

    [RelayCommand]
    private async Task Add()
    {
        var model = new Tour { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(7) };
        var dlg = new TourEditDialog(model);
        if (dlg.ShowDialog() == true)
        {
            await _service.AddAsync(model);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedTour == null) return;

        var copy = new Tour
        {
            Id = SelectedTour.Id,
            Title = SelectedTour.Title,
            Country = SelectedTour.Country,
            City = SelectedTour.City,
            StartDate = SelectedTour.StartDate,
            EndDate = SelectedTour.EndDate,
            Price = SelectedTour.Price,
            Description = SelectedTour.Description
        };

        var dlg = new TourEditDialog(copy);
        if (dlg.ShowDialog() == true)
        {
            SelectedTour.Title = copy.Title;
            SelectedTour.Country = copy.Country;
            SelectedTour.City = copy.City;
            SelectedTour.StartDate = copy.StartDate;
            SelectedTour.EndDate = copy.EndDate;
            SelectedTour.Price = copy.Price;
            SelectedTour.Description = copy.Description;

            await _service.UpdateAsync(SelectedTour);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedTour == null) return;
        await _service.DeleteAsync(SelectedTour);
        await Load();
    }
}
