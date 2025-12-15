using System.Windows;
using ArgoTour.Wpf.Entities;

namespace ArgoTour.Wpf.Dialogs;

public partial class EmployeeEditDialog : Window
{
    public Employee Model { get; }

    public EmployeeEditDialog(Employee model)
    {
        InitializeComponent();
        Model = model;
        DataContext = this;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Model.FullName))
        {
            MessageBox.Show("Заполни ФИО.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(Model.Position))
        {
            MessageBox.Show("Заполни должность.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }
}
