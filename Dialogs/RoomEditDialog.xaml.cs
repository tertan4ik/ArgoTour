using System.Globalization;
using System.Windows;
using ArgoTour.Wpf.Entities;

namespace ArgoTour.Wpf.Dialogs;

public partial class RoomEditDialog : Window
{
    public Room Model { get; }
    public List<Hotel> Hotels { get; }
    public Hotel? SelectedHotel { get; set; }

    public string SeatsText
    {
        get => Model.Seats.ToString(CultureInfo.InvariantCulture);
        set
        {
            if (int.TryParse(value, out var s)) Model.Seats = s;
        }
    }

    public string PriceText
    {
        get => Model.PricePerNight.ToString(CultureInfo.InvariantCulture);
        set
        {
            if (decimal.TryParse(value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var p))
                Model.PricePerNight = p;
        }
    }

    public RoomEditDialog(Room model, List<Hotel> hotels)
    {
        InitializeComponent();
        Model = model;
        Hotels = hotels;

        SelectedHotel = hotels.FirstOrDefault(h => h.Id == model.HotelId) ?? hotels.FirstOrDefault();
        if (SelectedHotel != null) Model.HotelId = SelectedHotel.Id;

        DataContext = this;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedHotel == null)
        {
            MessageBox.Show("Выбери отель.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Model.HotelId = SelectedHotel.Id;

        if (string.IsNullOrWhiteSpace(Model.RoomNumber))
        {
            MessageBox.Show("Заполни номер комнаты.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (Model.Seats <= 0)
        {
            MessageBox.Show("Количество мест должно быть > 0.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (Model.PricePerNight < 0)
        {
            MessageBox.Show("Цена не может быть отрицательной.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }
}
