using System.DirectoryServices.ActiveDirectory;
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
using System.Xml.Schema;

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
            App.EventHelper.StampViewCollectionChanged += EventHelper_StampViewCollectionChanged;
            App.EventHelper.SelectedStampChanged += EventHelper_SelectedStampChanged;
            App.EventHelper.StampInfoChanged += EventHelper_StampInfoChanged;
            dgStamps.SizeChanged += DgStamps_SizeChanged;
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
            if (App.AppShare.SelectedCategory != null)
            {
                path += " > " + App.AppShare.SelectedCategory.Value;
            }
            lblFilterPath.Content = path;
            ViewStamps();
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
                    ContextMenu continentMenu = new();
                    MenuItem continentMenuItem = new();
                    StackPanel continentMenuHeader = new();
                    Label continentMenuLabel = new();
                    continentMenuLabel.Content = "Add country to continent...";
                    Image continentMenuImage = new();
                    ImageSource continentMenuItemSource = new BitmapImage(new Uri("Images/add_16.png", UriKind.Relative));
                    continentMenuImage.Source = continentMenuItemSource;
                    continentMenuHeader.Orientation = Orientation.Horizontal;
                    continentMenuHeader.Children.Add(continentMenuImage);
                    continentMenuHeader.Children.Add(continentMenuLabel);
                    continentMenuItem.Header = continentMenuHeader;
                    continentMenuItem.Tag = continent;
                    continentMenu.Items.Add(continentMenuItem);
                    continentNode.ContextMenu = continentMenu;
                    continentMenuItem.Click += ContinentMenuItem_Click;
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

                        ContextMenu countryMenu = new();
                        MenuItem countryMenuItem = new();
                        StackPanel countryMenuItemHeader = new();
                        Label countryMenuItemLabel = new();
                        countryMenuItemLabel.Content = "Add publication country to country...";
                        Image countryMenuItemImage = new();
                        ImageSource countryMenuItemSource = new BitmapImage(new Uri("Images/add_16.png", UriKind.Relative));
                        countryMenuItemImage.Source = countryMenuItemSource;
                        countryMenuItemHeader.Children.Add(countryMenuItemImage);
                        countryMenuItemHeader.Children.Add(countryMenuItemLabel);
                        countryMenuItem.Header = countryMenuItemHeader;
                        countryMenuItem.Tag = country;
                        countryMenu.Items.Add(countryMenuItem);
                        countryNode.ContextMenu = countryMenu;
                        countryMenuItem.Click += CountryMenuItem_Click;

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
                                if (App.DataShare.PublicationCountryCategoryLinkCollection != null && App.DataShare.CategoryCollection != null)
                                {
                                    var links = App.DataShare.PublicationCountryCategoryLinkCollection.Where(x => x.PublicationCountryId == publication.Id).ToList();
                                    foreach (var link in links)
                                    {
                                        var category = App.DataShare.CategoryCollection.FirstOrDefault(x => x.Id == link.CategoryId);
                                        if (category != null)
                                        {
                                            TreeViewItem categoryNode = new();
                                            categoryNode.Tag = category;
                                            categoryNode.Header = category.Value;
                                            publicationNode.Items.Add(categoryNode);
                                            categoryNode.PreviewMouseLeftButtonDown += CategoryNode_PreviewMouseLeftButtonDown;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Mouse.OverrideCursor = c;
        }

        private void CountryMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var node = sender as MenuItem;
            if (node == null) return;
            var country = node.Tag as Entity.Country;
            if (country == null) return;
            Entity.PublicationCountry publicationCountry = new();
            publicationCountry.CountryId = country.Id;
            App.DialogHelper.ShowPublicationCountries(publicationCountry);
        }

        private void ContinentMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var node = sender as MenuItem;
            if (node == null) return;
            var continent = node.Tag as Entity.Continent;
            if (continent == null) return;
            Entity.Country country = new();
            country.ContinentId = continent.Id;
            App.DialogHelper.ShowCountries(country);
        }

        private void ViewStamps()
        {
            var node = tvwContinents.SelectedItem as TreeViewItem;
            if (node == null) return;
            var info = node.Tag;
            if (info is Entity.Continent || info is Entity.Country) return;
            var category = info as Entity.Category;
            if (category != null)
            {
                var parent = node.Parent as TreeViewItem;
                if (parent != null)
                {
                    var publicationCountry = parent.Tag as Entity.PublicationCountry;
                    if (publicationCountry != null)
                    {
                        App.DataShare.StampCollection = App.DataShare.Repositories.StampRepository.GetStampsByCountryCategory(publicationCountry.Id, category.Id);
                    }
                }
            }
            else
            {
                var publicationCountry = info as Entity.PublicationCountry;
                if (publicationCountry != null)
                {
                    App.DataShare.StampCollection = App.DataShare.Repositories.StampRepository.GetStampsByCountry(publicationCountry.Id);
                }
            }
        }

        private void CategoryNode_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var node = sender as TreeViewItem;
            if (node != null)
            {
                node.IsSelected = true;
                node.IsExpanded = true;
                App.AppShare.SelectedCategory = node.Tag as Entity.Category;
                SetFilterPath();
            }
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
                dgStamps.BeginInit();
                dgStamps.ItemsSource = null;
                dgStamps.EndInit();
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
            if (App.AppShare.SelectedContinent != null)
            {
                App.ToolsHelper.SafeAddingLine(_settings.Lines, "SelectedContinent:" + App.AppShare.SelectedContinent.Value);
            }
            if (App.AppShare.SelectedPublicationCountry != null)
            {
                App.ToolsHelper.SafeAddingLine(_settings.Lines, "SelectedPublicationCountry:" + App.AppShare.SelectedPublicationCountry.Value);
            }
            if (App.AppShare.SelectedCountry != null)
            {
                App.ToolsHelper.SafeAddingLine(_settings.Lines, "SelectedCountry:" + App.AppShare.SelectedCountry.Name);
            }
            if (App.AppShare.SelectedCategory != null)
            {
                App.ToolsHelper.SafeAddingLine(_settings.Lines, "SelectedCategory:" + App.AppShare.SelectedCategory.Value);
            }
            _settings.Save();
        }

        private void MainWindow_ContentRendered(object? sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DataShare.ResumeEvents();
            App.DataShare.GetAllData();
            SetEnvironmentGui();
            if (_settings.Lines.Count > 0)
            {
                foreach (var line in _settings.Lines)
                {
                    var arr = line.Split(Convert.ToChar(":"));
                    if (arr.Length >= 2)
                    {
                        if (arr[0].ToLower() == "selectedcontinent" && App.DataShare.ContinentCollection != null)
                        {
                            var continent = App.DataShare.ContinentCollection.FirstOrDefault(x => x.Value == arr[1]);
                            App.AppShare.SelectedContinent = continent;
                        }
                        if (arr[0].ToLower() == "selectedcountry" && App.DataShare.CountryCollection != null)
                        {
                            var country = App.DataShare.CountryCollection.FirstOrDefault(x => x.Name == arr[1]);
                            App.AppShare.SelectedCountry = country;
                        }
                        if (arr[0].ToLower() == "selectedpublicationcountry" && App.DataShare.PublicationCountryCollection != null)
                        {
                            var pubCountry = App.DataShare.PublicationCountryCollection.FirstOrDefault(x => x.Value == arr[1]);
                            App.AppShare.SelectedPublicationCountry = pubCountry;
                        }
                        if (arr[0].ToLower() == "selectedcategory" && App.DataShare.CategoryCollection != null)
                        {
                            var category = App.DataShare.CategoryCollection.FirstOrDefault(x => x.Value == arr[1]);
                            App.AppShare.SelectedCategory = category;
                        }
                    }
                }
                if (App.AppShare.SelectedContinent != null)
                {
                    foreach (var item in tvwContinents.Items)
                    {
                        var node = item as TreeViewItem;
                        if (node != null)
                        {
                            var contiennt = node.Tag as Entity.Continent;
                            if (contiennt != null && contiennt.Value == App.AppShare.SelectedContinent.Value)
                            {
                                node.IsExpanded = true;
                                node.IsSelected = true;
                                if (App.AppShare.SelectedCountry != null)
                                {
                                    foreach (var item2 in node.Items)
                                    {
                                        var node2 = item2 as TreeViewItem;
                                        if (node2 != null)
                                        {
                                            var country = node2.Tag as Entity.Country;
                                            if (country != null && App.AppShare.SelectedCountry.Name == country.Name)
                                            {
                                                node.IsSelected = false;
                                                node2.IsExpanded = true;
                                                node2.IsSelected = true;
                                                if (App.AppShare.SelectedPublicationCountry != null)
                                                {
                                                    foreach (var item3 in node2.Items)
                                                    {
                                                        var node3 = item3 as TreeViewItem;
                                                        if (node3 != null)
                                                        {
                                                            var publicatedCountry = node3.Tag as Entity.PublicationCountry;
                                                            if (publicatedCountry != null && App.AppShare.SelectedPublicationCountry.Value == publicatedCountry.Value)
                                                            {
                                                                node2.IsSelected = false;
                                                                node3.IsExpanded = true;
                                                                node3.IsSelected = true;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                SetFilterPath();
            }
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
            var stamp = new Entity.Stamp();
            if (App.AppShare.SelectedPublicationCountry != null)
                stamp.PublicationCountryId = App.AppShare.SelectedPublicationCountry.Id;
            App.DialogHelper.ShowStamp(new());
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

        private void btnColors_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowColors(null);
        }

        private void btnCatalogs_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowCatalogs(null);
        }

        private void btnCoins_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowCoins(null);
        }

        private void btnPublicationCountryCoinLink_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowPublicationCountryCoinLinks(null);
        }
        private void EventHelper_StampViewCollectionChanged(object sender, EventArgs e)
        {
            dgStamps.BeginInit();
            dgStamps.ItemsSource = App.DataShare.StampViewCollection;
            dgStamps.EndInit();
        }
        private void DgStamps_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            var width = dgStamps.ActualWidth;
            dgStamps.Columns[5].Width = width - 100 - 100 - 80 - 48 - 100 - 100 - 2;
        }

        private void dgStamps_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var item = dgStamps.SelectedItem as Models.StampView;
            if (item != null && App.DataShare.StampCollection != null)
            {
                var stamp = App.DataShare.StampCollection.FirstOrDefault(x => x.Id == item.Id);
                if (stamp != null)
                {
                    App.EventHelper.RaiseSelectedStampChangedEvent(stamp);
                }
            }
        }

        private void dgStamps_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = dgStamps.SelectedItem as Models.StampView;
            if (item != null && App.DataShare.StampCollection != null)
            {
                var stamp = App.DataShare.StampCollection.FirstOrDefault(x => x.Id == item.Id);
                if (stamp != null)
                    stamp.FormattetIssued = App.ToolsHelper.ConvertIssuedToString(stamp.Issued);
                App.DialogHelper.ShowStamp(stamp);
            }
        }

        private void btnStampClone_Click(object sender, RoutedEventArgs e)
        {
            var stamp = btnStampClone.Tag as Entity.Stamp;
            if (stamp != null)
            {
                Entity.Stamp newStamp = new()
                {
                    CatalogId = stamp.CatalogId,
                    CategoryId = stamp.CategoryId,
                    ClassId = stamp.ClassId,
                    CoinId = stamp.CoinId,
                    ColorId = stamp.ColorId,
                    Description = stamp.Description,
                    Design = stamp.Design,
                    FaceValue = stamp.FaceValue,
                    FormattetIssued = stamp.FormattetIssued,
                    Height = stamp.Height,
                    Id = 0,
                    ImperforationHId = stamp.ImperforationHId,
                    ImperforationVId = stamp.ImperforationVId,
                    Issued = stamp.Issued,
                    Motive = stamp.Motive,
                    Number = stamp.Number,
                    NumberPrefix = stamp.NumberPrefix,
                    NumberSuffix = stamp.NumberSuffix,
                    PublicationCountryId = stamp.PublicationCountryId,
                    TopicId = stamp.TopicId,
                    TypeId = stamp.TypeId,
                    Width = stamp.Width
                };
                App.DialogHelper.ShowStamp(newStamp);
            }
        }
        private void EventHelper_SelectedStampChanged(object sender, Internals.StampEventArgs e)
        {            
            btnStampClone.Tag = e.Stamp;
            btnStampClone.IsEnabled = true;
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            imgStamp.BeginInit();
            imgStamp.Source = null;
            imgStamp.EndInit();
            var image = App.DataShare.Repositories.StampImageRepository.GetByStamp(e.Stamp.Id);
            if (image != null)
            {
                if (image.SearchingImage != null)
                {
                    imgStamp.BeginInit();
                    imgStamp.Source = App.ToolsHelper.ConvertByteArrayToBitmapImage(image.SearchingImage);
                    imgStamp.EndInit();
                }
                if (image.DisplayImage != null)
                {
                    imgStamp.BeginInit();
                    imgStamp.Source = App.ToolsHelper.ConvertByteArrayToBitmapImage(image.DisplayImage);
                    imgStamp.EndInit();
                }
            }
            Mouse.OverrideCursor = c;
        }
        private void EventHelper_StampInfoChanged(object sender, Internals.StampEventArgs e)
        {
            ViewStamps();
        }

        private void btnTopics_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowTopics(null);
        }

        private void dgStamps_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var item = dgStamps.SelectedItem as Models.StampView;
            if (item == null || App.DataShare.StampCollection == null) return;
            var stamp = App.DataShare.StampCollection.FirstOrDefault(x => x.Id == item.Id);
            if (stamp == null) return;
            if (e.Key == Key.Return || e.Key == Key.Enter)
            {
                e.Handled = true;
                App.DialogHelper.ShowStamp(stamp);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (txtFilterColor.Text == "" && txtFilterNumberFrom.Text == "" && txtFilterNumberTo.Text == "" && txtFilterYearFrom.Text == "" && txtFilterYearTo.Text == "") return;
            var items = App.DataShare.StampViewCollection;
            if (items == null || items.Count == 0) return;
            if (txtFilterColor.Text != "")
            {
                items = items.Where(x => x.Color != null && x.Color.ToLower().Contains(txtFilterColor.Text.ToLower())).ToList();
            }
            if (txtFilterYearFrom.Text != "" || txtFilterYearTo.Text != "")
            {
                long yearFrom = 0;
                long yearTo = 0;
                long.TryParse(txtFilterYearFrom.Text, out yearFrom);
                long.TryParse(txtFilterYearTo.Text, out yearTo);

                if (txtFilterYearFrom.Text != "" && txtFilterYearTo.Text != "")
                {
                    items = items.Where(x => App.ToolsHelper.YearPart(x.Issued) >= yearFrom && App.ToolsHelper.YearPart(x.Issued) <= yearTo).ToList();
                }
                else
                {
                    if (txtFilterYearFrom.Text != "" && txtFilterYearTo.Text == "")
                    {
                        items = items.Where(x => App.ToolsHelper.YearPart(x.Issued) >= yearFrom).ToList();
                    }
                    else
                    {
                        if (txtFilterYearFrom.Text == "" && txtFilterYearTo.Text != "")
                        {
                            items = items.Where(x => App.ToolsHelper.YearPart(x.Issued) <= yearTo).ToList();
                        }
                    }
                }
            }
            dgStamps.BeginInit();
            dgStamps.ItemsSource = items;
            dgStamps.EndInit();
        }

        private void btnClearFiler_Click(object sender, RoutedEventArgs e)
        {
            dgStamps.BeginInit();
            dgStamps.ItemsSource = App.DataShare.StampViewCollection;
            dgStamps.EndInit();
        }

        private void btnSuppliers_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowSuppliers(null);
        }

        private void btnSupplierDeals_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowSupplierdeals(null);
        }

        private void btnLocations_Click(object sender, RoutedEventArgs e)
        {
            App.DialogHelper.ShowLocations(null);
        }
    }
}