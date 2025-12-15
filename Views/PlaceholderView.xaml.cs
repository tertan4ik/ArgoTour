using System.Windows.Controls;

namespace ArgoTour.Wpf.Views;

public partial class PlaceholderView : UserControl
{
    public PlaceholderView()
    {
        InitializeComponent();
        TitleText.Text = "Раздел";
    }

    public PlaceholderView(string title) : this()
    {
        TitleText.Text = title;
    }
}
