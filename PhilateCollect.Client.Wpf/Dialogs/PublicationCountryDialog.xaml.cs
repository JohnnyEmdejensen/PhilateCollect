using PhilateCollect.Entity;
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
    /// Interaction logic for PublicationCountryDialog.xaml
    /// </summary>
    public partial class PublicationCountryDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.PublicationCountry? _publicationCountry;
        private IEnumerable<TextBox>? _textboxes;
        public PublicationCountryDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += PublicationCountryDialog_ContentRendered;
            Closing += PublicationCountryDialog_Closing;
            KeyDown += PublicationCountryDialog_KeyDown;
            App.EventHelper.PublicationCountryCollectionChanged += EventHelper_PublicationCountryCollectionChanged;
            App.EventHelper.CountryCollectionChanged += EventHelper_CountryCollectionChanged;
            FillControls();
            _settings.Load();
        }


        private bool DataValidated()
        {
            bool result = true;
            _publicationCountry = DataContext as Entity.PublicationCountry;
            if (_publicationCountry == null) return false;
            if (string.IsNullOrEmpty(_publicationCountry.Key) || string.IsNullOrEmpty(_publicationCountry.Value) || string.IsNullOrEmpty(_publicationCountry.UKValue))
            {
                result = false;
            }
            return result;
        }
        private void DoAdd()
        {
            _publicationCountry = new();
            DataContext = _publicationCountry;
            SetGui();
            txtKey.Focus();
        }
        private void DoClose()
        {
            bool allow = true;

            if (allow)
                Close();
        }
        private void DoDelete()
        {
            _publicationCountry = DataContext as Entity.PublicationCountry;
            var message = App.Current.Resources["wanttodeletepublicationcountry"].ToString();
            var title = App.Current.Resources["deletepublicationcountry"].ToString();
            if (message != null && title != null && _publicationCountry != null)
            {
                message = string.Format(message, _publicationCountry.Value).Replace("|", Environment.NewLine);
                if (MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    if (_publicationCountry != null)
                    {
                        App.DataShare.Repositories.PublicationCountryRepository.Delete(_publicationCountry.Id);
                    }
                }
            }
        }
        private void DoSave(bool CloseAfter)
        {
            _publicationCountry = DataContext as Entity.PublicationCountry;
            if (_publicationCountry == null || !DataValidated()) return;
            if (_publicationCountry.Id == 0)
            {
                _publicationCountry = App.DataShare.Repositories.PublicationCountryRepository.Create(_publicationCountry);
            }
            else
            {
                _publicationCountry = App.DataShare.Repositories.PublicationCountryRepository.Update(_publicationCountry);
            }
            DataContext = _publicationCountry;
            SetGui();
            if (CloseAfter)
                Close();
        }
        private void FillControls()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCountryCombobox(cboCountry, App.DataShare.CountryCollection);
            App.DialogHelper.FillPublicationCountryGrid(dgPublicationCountry, App.DataShare.PublicationCountryCollection);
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
            _publicationCountry = DataContext as Entity.PublicationCountry;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_publicationCountry == null) return;
            if (_publicationCountry.Id == 0)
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
        private void PublicationCountryDialog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                DoClose();
            }
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                if (e.Key == Key.S && btnSave.IsEnabled)
                {
                    e.Handled = true;
                    DoSave(false);
                }
                if (e.Key == Key.N && btnAdd.IsEnabled)
                {
                    e.Handled = true;
                    DoAdd();
                }
                if (e.Key == Key.D || e.Key == Key.Delete && btnDelete.IsEnabled)
                {
                    e.Handled = true;
                    DoDelete();
                }
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                {
                    if (e.Key == Key.S && btnSaveClose.IsEnabled)
                    {
                        e.Handled = true;
                        DoSave(true);
                    }
                }
            }
        }

        private void PublicationCountryDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void PublicationCountryDialog_ContentRendered(object? sender, EventArgs e)
        {
            _publicationCountry = DataContext as Entity.PublicationCountry;
            SetGui();
            SetEnvironments();
            if (_publicationCountry != null && _publicationCountry.Id == 0)
                txtKey.Focus();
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

        private void dgPublicationCountry_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _publicationCountry = dgPublicationCountry.SelectedItem as Entity.PublicationCountry;
            DataContext = _publicationCountry;
            SetGui();
            txtKey.Focus();
        }

        private void lblCountry_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            App.DialogHelper.ShowCountries(new());
        }
        private void Ctrl_GotFocus(object sender, RoutedEventArgs e)
        {
            var item = sender as TextBox;
            if (item != null)
            {
                item.SelectAll();
            }
        }
        private void EventHelper_CountryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCountryCombobox(cboCountry, App.DataShare.CountryCollection);
            Mouse.OverrideCursor = c;
        }

        private void EventHelper_PublicationCountryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillPublicationCountryGrid(dgPublicationCountry, App.DataShare.PublicationCountryCollection);
            Mouse.OverrideCursor = c;
        }
    }
}
