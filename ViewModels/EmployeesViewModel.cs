using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArgoTour.Wpf.Entities;
using ArgoTour.Wpf.Services;
using ArgoTour.Wpf.Dialogs;

namespace ArgoTour.Wpf.ViewModels;

public partial class EmployeesViewModel : ObservableObject
{
    private readonly EmployeeService _service;

    public ObservableCollection<Employee> Employees { get; } = new();
    public ICollectionView EmployeesView { get; }

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private Employee? selectedEmployee;

    public bool HasSelection => SelectedEmployee != null;

    public EmployeesViewModel(EmployeeService service)
    {
        _service = service;

        EmployeesView = CollectionViewSource.GetDefaultView(Employees);
        EmployeesView.Filter = FilterEmployee;

        LoadCommand.Execute(null);
    }

    partial void OnSelectedEmployeeChanged(Employee? value) => OnPropertyChanged(nameof(HasSelection));
    partial void OnSearchTextChanged(string value) => EmployeesView.Refresh();

    private bool FilterEmployee(object obj)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim().ToLowerInvariant();
        if (obj is not Employee e) return false;

        return (e.FullName ?? "").ToLowerInvariant().Contains(q)
            || (e.Position ?? "").ToLowerInvariant().Contains(q);
    }

    [RelayCommand]
    private async Task Load()
    {
        Employees.Clear();
        var list = await _service.GetAllAsync();
        foreach (var e in list) Employees.Add(e);
        EmployeesView.Refresh();
    }

    [RelayCommand]
    private async Task Add()
    {
        var model = new Employee();
        var dlg = new EmployeeEditDialog(model);
        if (dlg.ShowDialog() == true)
        {
            await _service.AddAsync(model);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedEmployee == null) return;

        var copy = new Employee { Id = SelectedEmployee.Id, FullName = SelectedEmployee.FullName, Position = SelectedEmployee.Position };
        var dlg = new EmployeeEditDialog(copy);
        if (dlg.ShowDialog() == true)
        {
            SelectedEmployee.FullName = copy.FullName;
            SelectedEmployee.Position = copy.Position;

            await _service.UpdateAsync(SelectedEmployee);
            await Load();
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedEmployee == null) return;
        await _service.DeleteAsync(SelectedEmployee);
        await Load();
    }
}
