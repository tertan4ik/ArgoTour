using System.Windows;
using ArgoTour.Wpf.Entities;

namespace ArgoTour.Wpf.Dialogs;

public partial class ClientEditDialog : Window
{
    public Client Model { get; }

    public ClientEditDialog(Client model)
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

        DialogResult = true;
        Close();
    }
}
