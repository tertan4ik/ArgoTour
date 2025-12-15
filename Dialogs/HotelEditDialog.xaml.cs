using System.Windows;
using ArgoTour.Wpf.Entities;

namespace ArgoTour.Wpf.Dialogs;

public partial class HotelEditDialog : Window
{
    public Hotel Model { get; }

    public HotelEditDialog(Hotel model)
    {
        InitializeComponent();
        Model = model;
        DataContext = this;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Model.Name) ||
            string.IsNullOrWhiteSpace(Model.Country) ||
            string.IsNullOrWhiteSpace(Model.City))
        {
            MessageBox.Show("Заполни: Название, Страна, Город.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }
}
