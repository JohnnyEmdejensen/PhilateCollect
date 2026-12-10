using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PhilateCollect.Client.Wpf.Dialogs
{
    /// <summary>
    /// Interaction logic for StampDialog.xaml
    /// </summary>
    public partial class StampDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.Stamp? _stamp;
        private Entity.StampImage? _image;
        private IEnumerable<TextBox>? _textboxes;
        public StampDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += StampDialog_ContentRendered;
            Closing += StampDialog_Closing;
            KeyDown += StampDialog_KeyDown;
            FillControls();
            App.EventHelper.CatalogCollectionChanged += EventHelper_CatalogCollectionChanged;
            App.EventHelper.CategoryCollectionChanged += EventHelper_CategoryCollectionChanged;
            App.EventHelper.CoinCollectionChanged += EventHelper_CoinCollectionChanged;
            App.EventHelper.ColorCollectionChanged += EventHelper_ColorCollectionChanged;
            App.EventHelper.PublicationCountryCollectionChanged += EventHelper_PublicationCountryCollectionChanged;
            App.EventHelper.TopicCollectionChanged += EventHelper_TopicCollectionChanged;
            _settings.Load();
        }


        private void DoAdd()
        {
            _stamp = new();
            DataContext = _stamp;
            SetGui();
        }
        private void DoClose()
        {
            bool allow = true;

            if (allow)
                Close();
        }
        private void DoDelete()
        {

        }
        private void DoSave(bool CloseAfter)
        {
            _stamp = DataContext as Entity.Stamp;
            if (_stamp == null) return;
            long issued = 0;
            if ( long.TryParse(txtIssued.Text, out issued))
            {
                _stamp.Issued = issued;
            }
            if (_stamp.Id == 0)
            {
                _stamp = App.DataShare.Repositories.StampRepository.Create(_stamp);
            }
            else
            {
                _stamp = App.DataShare.Repositories.StampRepository.Update(_stamp);
            }
            DataContext = _stamp;
            SetGui();
            App.EventHelper.RaiseStampInfoChangedEvent(_stamp);
            if (CloseAfter)
                DoClose();
        }
        private void FillControls()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillPublicationCountryComboBox(cboCountry, App.DataShare.PublicationCountryCollection);
            App.DialogHelper.FillCatalogCombobox(cboCatalog, App.DataShare.CatalogCollection);
            App.DialogHelper.FillCoinCombobox(cboCoin, App.ToolsHelper.CoinCountryFilter(cboCountry.SelectedItem as Entity.PublicationCountry));
            App.DialogHelper.FillColorCombobox(cboColor, App.DataShare.ColorCollection);
            App.DialogHelper.FillCategoryComboBox(cboCategory, App.ToolsHelper.CategoryCountryFilter( cboCountry.SelectedItem as Entity.PublicationCountry));
            App.DialogHelper.FillTopicCombobox(cboTopic, App.DataShare.TopicCollection);
            Mouse.OverrideCursor = c;
        }
        private void SetEnvironments()
        {
            _textboxes = App.ToolsHelper.FindVisualChildren<TextBox>(this);
            foreach (var ctrl in _textboxes)
            {
                ctrl.GotFocus += Ctrl_GotFocus;
            }
        }
        private void SetGui()
        {
            _stamp = DataContext as Entity.Stamp;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_stamp == null) return;
            if (_stamp.Id == 0)
            {
                btnAdd.IsEnabled = false;
                btnSave.IsEnabled = true;
                btnSaveClose.IsEnabled = true;
                btnDelete.IsEnabled = false;
            }
            else
            {
                btnAdd.IsEnabled = true;
                btnSave.IsEnabled = true;
                btnSaveClose.IsEnabled = true;
                btnDelete.IsEnabled = true;
            }
        }

        private void StampDialog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                DoClose();
            }
            if (e.Key == Key.Delete && btnDelete.IsEnabled)
            {
                e.Handled = true;
                btnDelete.Focus();
                DoDelete();
            }
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                if (e.Key == Key.N && btnAdd.IsEnabled)
                {
                    e.Handled = true;
                    btnAdd.Focus();
                    DoAdd();
                }
                if (e.Key == Key.S && btnSave.IsEnabled)
                {
                    e.Handled = true;
                    btnSave.Focus();
                    DoSave(false);
                }
                if (e.Key == Key.D && btnDelete.IsEnabled)
                {
                    e.Handled = true;
                    btnDelete.Focus();
                    DoDelete();
                }
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                {
                    if (e.Key == Key.S && btnSaveClose.IsEnabled)
                    {
                        e.Handled = true;
                        btnSaveClose.Focus();
                        DoSave(true);
                    }
                }
            }

        }

        private void StampDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void StampDialog_ContentRendered(object? sender, EventArgs e)
        {
            _stamp = DataContext as Entity.Stamp;
            SetGui();
            SetEnvironments();
            if (_stamp != null && _stamp.Id == 0)
                txtNumber.Focus();
        }

        private void TextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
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
            DoClose();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            DoAdd();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DoSave(false);
        }

        private void btnSaveClose_Click(object sender, RoutedEventArgs e)
        {
            DoSave(true);
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            DoDelete();
        }
        private void Ctrl_GotFocus(object sender, RoutedEventArgs e)
        {
            var item = sender as TextBox;
            if (item != null)
            {
                item.SelectAll();
            }
        }

        private void lblCountry_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void lblCatelog_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void lblCatalog_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void cboCountry_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCoinCombobox(cboCoin, App.ToolsHelper.CoinCountryFilter(cboCountry.SelectedItem as Entity.PublicationCountry));
            App.DialogHelper.FillCategoryComboBox(cboCategory, App.ToolsHelper.CategoryCountryFilter(cboCountry.SelectedItem as Entity.PublicationCountry));
            Mouse.OverrideCursor = c;
        }

        private void lblColor_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Entity.Color color = new();
            App.DialogHelper.ShowColors(color);
        }

        private void lblTackH_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void lblTackV_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void lblTopic_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            App.DialogHelper.ShowTopics(new());
        }

        private void lblClass_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void btnFindMotive_Click(object sender, RoutedEventArgs e)
        {

        }

        private void lblCategory_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }
        private void EventHelper_ColorCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillColorCombobox(cboColor, App.DataShare.ColorCollection);
            Mouse.OverrideCursor = c;
        }

        private void EventHelper_CoinCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCoinCombobox(cboCoin, App.ToolsHelper.CoinCountryFilter(cboCountry.SelectedItem as Entity.PublicationCountry));
            Mouse.OverrideCursor = c;
        }

        private void EventHelper_CategoryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCategoryComboBox(cboCategory, App.ToolsHelper.CategoryCountryFilter(cboCountry.SelectedItem as Entity.PublicationCountry));
            Mouse.OverrideCursor = c;
        }

        private void EventHelper_CatalogCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCatalogCombobox(cboCatalog, App.DataShare.CatalogCollection);
            Mouse.OverrideCursor = c;
        }
        private void EventHelper_PublicationCountryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillPublicationCountryComboBox(cboCountry, App.DataShare.PublicationCountryCollection);
            Mouse.OverrideCursor = c;
        }

        private void EventHelper_TopicCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillTopicCombobox(cboTopic, App.DataShare.TopicCollection);
            Mouse.OverrideCursor = c;
        }
    }
}
