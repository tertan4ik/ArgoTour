using System.Globalization;
using System.Windows;
using ArgoTour.Wpf.Entities;

namespace ArgoTour.Wpf.Dialogs;

public partial class TourEditDialog : Window
{
    public Tour Model { get; }

    public string PriceText
    {
        get => Model.Price.ToString(CultureInfo.InvariantCulture);
        set
        {
            if (decimal.TryParse(value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var p))
                Model.Price = p;
        }
    }

    public TourEditDialog(Tour model)
    {
        InitializeComponent();
        Model = model;

        if (Model.StartDate == default) Model.StartDate = DateTime.Today;
        if (Model.EndDate == default) Model.EndDate = DateTime.Today;

        DataContext = this;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Model.Title) ||
            string.IsNullOrWhiteSpace(Model.Country) ||
            string.IsNullOrWhiteSpace(Model.City))
        {
            MessageBox.Show("Заполни: Название, Страна, Город.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (Model.EndDate < Model.StartDate)
        {
            MessageBox.Show("Дата окончания не может быть раньше даты начала.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }
}
