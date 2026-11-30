using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PhilateCollect.Client.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Internals.DialogSettings _settings;
        public MainWindow()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += MainWindow_ContentRendered;
            Closing += MainWindow_Closing;
            KeyDown += MainWindow_KeyDown;
            _settings.Load();
        }


        private void SetViewsGui(RibbonToggleButton? Button)
        {
            if (Button == null) return;
            tglViewMango.IsChecked = false;
            tglViewStamps.IsChecked = false;
            tglViewStocks.IsChecked = false;
            Button.IsChecked = true;
            if (tglViewStamps.IsChecked.HasValue && tglViewStamps.IsChecked.Value)
            {
                grdViewStamps.Visibility = Visibility.Visible;
                grdViewStocks.Visibility = Visibility.Collapsed;
                grdViewMangos.Visibility = Visibility.Collapsed;
            }
            if (tglViewStocks.IsChecked.HasValue && tglViewStocks.IsChecked.Value)
            {
                grdViewStamps.Visibility = Visibility.Collapsed;
                grdViewStocks.Visibility = Visibility.Visible;
                grdViewMangos.Visibility = Visibility.Collapsed;
            }
            if (tglViewMango.IsChecked.HasValue && tglViewMango.IsChecked.Value)
            {
                grdViewStamps.Visibility = Visibility.Collapsed;
                grdViewStocks.Visibility = Visibility.Collapsed;
                grdViewMangos.Visibility = Visibility.Visible;
            }
        }
        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void MainWindow_ContentRendered(object? sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DataShare.ResumeEvents();
            App.DataShare.GetAllData();
            Mouse.OverrideCursor = c;
        }
        private void imgMin_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState.Minimized;

        }

        private void imgMax_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState.Maximized;
            imgRes.Visibility = Visibility.Visible;
            imgMax.Visibility = Visibility.Collapsed;

        }

        private void imgRes_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState.Normal;
            imgRes.Visibility = Visibility.Collapsed;
            imgMax.Visibility = Visibility.Visible;
        }

        private void imgCls_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            App.Current.Shutdown();

        }

        private void TextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void tglViewStamps_Click(object sender, RoutedEventArgs e)
        {
            SetViewsGui(sender as RibbonToggleButton);
        }

        private void tglViewStocks_Click(object sender, RoutedEventArgs e)
        {
            SetViewsGui(sender as RibbonToggleButton);
        }

        private void tglViewMango_Click(object sender, RoutedEventArgs e)
        {
            SetViewsGui(sender as RibbonToggleButton);
        }

        private void btnCountries_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowCountries(null);
        }

        private void btnPuplationCountries_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnCreateStamp_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}