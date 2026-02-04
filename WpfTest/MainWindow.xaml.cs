using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ChangeColor(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (Prosto == null || RSlider == null || GSlider == null || BSlider == null)
                return;
            if (Prosto == null || RLabel == null || GLabel == null || BLabel == null)
                return;

            byte r = (byte)RSlider.Value;
            byte g = (byte)GSlider.Value;
            byte b = (byte)BSlider.Value;

            RLabel.Content = r.ToString();
            GLabel.Content = g.ToString();
            BLabel.Content = b.ToString();

            Prosto.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private void Buttonclicked(object sender, RoutedEventArgs e)
        {
            byte r = (byte)RSlider.Value;
            byte g = (byte)GSlider.Value;
            byte b = (byte)BSlider.Value;

            RLabel.Content = r.ToString();
            GLabel.Content = g.ToString();
            BLabel.Content = b.ToString();
            Ye.Content = $"{r},{g},{b}";
            Ye.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
        }
    }
}