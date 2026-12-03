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
            App.EventHelper.ContinentCollectionChanged += EventHelper_ContinentCollectionChanged;
            App.EventHelper.CountryCollectionChanged += EventHelper_CountryCollectionChanged;
            _settings.Load();
        }

        private void SetFilterPath()
        {
            string path = string.Empty;
            if (App.AppShare.SelectedContinent != null)
            {
                path = App.AppShare.SelectedContinent.Value;
            }
            if (App.AppShare.SelectedCountry != null)
            {
                path += " > " + App.AppShare.SelectedCountry.Name;
            }
            if (App.AppShare.SelectedPublicationCountry != null)
            {
                path += " > " + App.AppShare.SelectedPublicationCountry.Value;
            }
            lblFilterPath.Content = path;
        }
        private void SetEnvironmentGui()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            tvwContinents.Items.Clear();
            if (App.DataShare.ContinentCollection != null && App.DataShare.CountryCollection != null)
            {
                foreach (var continent in App.DataShare.ContinentCollection)
                {
                    var countries = App.DataShare.CountryCollection.Where(x => x.ContinentId == continent.Id).ToList();
                    ImageSource imgFolder = new BitmapImage(new Uri("Images/folder_closed_16.png", UriKind.Relative));
                    if (countries.Count > 0)
                        imgFolder = new BitmapImage(new Uri("Images/folder_16.png", UriKind.Relative));
                    StackPanel panel = new();
                    panel.Orientation = Orientation.Horizontal;
                    Image continentImage = new();
                    continentImage.Source = imgFolder;
                    Label continentHeader = new();
                    continentHeader.Padding = new Thickness(4, 0, 0, 0);
                    continentHeader.Content = continent.Value;
                    panel.Children.Add(continentImage);
                    panel.Children.Add(continentHeader);

                    TreeViewItem continentNode = new TreeViewItem();
                    continentNode.Tag = continent;
                    continentNode.Header = panel;
                    if (tvwContinents.Items != null)
                        tvwContinents.Items.Add(continentNode);
                    continentNode.PreviewMouseLeftButtonDown += ContinentNode_PreviewMouseLeftButtonDown;
                    foreach (var country in countries)
                    {
                        List<Entity.PublicationCountry>? publicationcountries = null;
                        if (App.DataShare.PublicationCountryCollection != null)
                            publicationcountries = App.DataShare.PublicationCountryCollection.Where(x => x.CountryId == country.Id).ToList();
                        ImageSource imgFlag = new BitmapImage(new Uri("Images/folder_closed_16.png", UriKind.Relative));
                        if (country.FlagImage != null)
                            imgFlag = App.ToolsHelper.ConvertByteArrayToBitmapImage(country.FlagImage);
                        StackPanel panel1 = new();
                        panel1.Orientation = Orientation.Horizontal;
                        panel1.VerticalAlignment = VerticalAlignment.Center;
                        panel1.Height = 24;
                        Image countryImage = new();
                        countryImage.Width = 16;
                        countryImage.Height = 16;
                        countryImage.Source = imgFlag;
                        Label countryHeader = new();
                        countryHeader.VerticalContentAlignment = VerticalAlignment.Center;
                        countryHeader.Padding = new Thickness(8, 0, 0, 0);
                        countryHeader.Content = country.Name;
                        panel1.Children.Add(countryImage);
                        panel1.Children.Add(countryHeader);
                        TreeViewItem countryNode = new();
                        countryNode.Tag = country;
                        countryNode.Header = panel1;
                        continentNode.Items.Add(countryNode);
                        countryNode.PreviewMouseLeftButtonDown += CountryNode_PreviewMouseLeftButtonDown;
                        if (publicationcountries != null)
                        {
                            foreach (var publication in publicationcountries)
                            {
                                TreeViewItem publicationNode = new();
                                publicationNode.Tag = publication;
                                publicationNode.Header = publication.Value;
                                countryNode.Items.Add(publicationNode);
                                publicationNode.PreviewMouseLeftButtonDown += PublicationNode_PreviewMouseLeftButtonDown;
                            }
                        }
                    }
                }
            }
            Mouse.OverrideCursor = c;
        }

        private void PublicationNode_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var node = sender as TreeViewItem;
            if (node != null)
            {
                node.IsSelected = true;
                node.IsExpanded = true;
                App.AppShare.SelectedPublicationCountry = node.Tag as Entity.PublicationCountry;
                SetFilterPath();
            }
        }

        private void CountryNode_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var node = sender as TreeViewItem;
            if (node != null)
            {
                node.IsSelected = true;
                node.IsExpanded = true;
                App.AppShare.SelectedCountry = node.Tag as Entity.Country;
                SetFilterPath();
            }
        }

        private void ContinentNode_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var node = sender as TreeViewItem;
            if (node != null)
            {
                node.IsSelected = true;
                node.IsExpanded = true;
                App.AppShare.SelectedContinent = node.Tag as Entity.Continent;
                App.AppShare.SelectedCountry = null;
                App.AppShare.SelectedPublicationCountry = null;
                SetFilterPath();
            }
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
            SetEnvironmentGui();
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
            App.DialogHelper.ShowPublicationCountries(null);
        }

        private void btnCreateStamp_Click(object sender, RoutedEventArgs e)
        {

        }

        private void EventHelper_CountryCollectionChanged(object sender, EventArgs e)
        {
            SetEnvironmentGui();
        }

        private void EventHelper_ContinentCollectionChanged(object sender, EventArgs e)
        {
            SetEnvironmentGui();
        }

        private void btnContinents_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowContinents(null);
        }

        private void btnCategories_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowCategories(null);
        }

        private void btnPublicationCountryCategoryLink_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowPublicationCountryCategoryLink(null);
        }
    }
}