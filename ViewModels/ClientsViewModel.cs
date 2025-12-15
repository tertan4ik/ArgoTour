using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArgoTour.Wpf.Entities;
using ArgoTour.Wpf.Services;
using ArgoTour.Wpf.Dialogs;

namespace ArgoTour.Wpf.ViewModels;

public partial class ClientsViewModel : ObservableObject
{
    private readonly ClientService _service;

    public ObservableCollection<Client> Clients { get; } = new();
    public ICollectionView ClientsView { get; }

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private Client? selectedClient;

    public bool HasSelection => SelectedClient != null;

    public ClientsViewModel(ClientService service)
    {
        _service = service;

        ClientsView = CollectionViewSource.GetDefaultView(Clients);
        ClientsView.Filter = FilterClient;

        LoadCommand.Execute(null);
    }

    partial void OnSelectedClientChanged(Client? value) => OnPropertyChanged(nameof(HasSelection));
    partial void OnSearchTextChanged(string value) => ClientsView.Refresh();

    private bool FilterClient(object obj)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim().ToLowerInvariant();
        if (obj is not Client c) return false;

        return (c.FullName ?? "").ToLowerInvariant().Contains(q)
            || (c.Phone ?? "").ToLowerInvariant().Contains(q)
            || (c.Email ?? "").ToLowerInvariant().Contains(q);
    }

    [RelayCommand]
    private async Task Load()
    {
        Clients.Clear();
        var list = await _service.GetAllAsync();
        foreach (var c in list) Clients.Add(c);
        ClientsView.Refresh();
    }

    [RelayCommand]
    private async Task Add()
    {
        var model = new Client();
        var dlg = new ClientEditDialog(model);
        if (dlg.ShowDialog() == true)
        {
            await _service.AddAsync(model);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedClient == null) return;

        var copy = new Client { Id = SelectedClient.Id, FullName = SelectedClient.FullName, Phone = SelectedClient.Phone, Email = SelectedClient.Email };
        var dlg = new ClientEditDialog(copy);
        if (dlg.ShowDialog() == true)
        {
            SelectedClient.FullName = copy.FullName;
            SelectedClient.Phone = copy.Phone;
            SelectedClient.Email = copy.Email;

            await _service.UpdateAsync(SelectedClient);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedClient == null) return;
        await _service.DeleteAsync(SelectedClient);
        await Load();
    }
}
