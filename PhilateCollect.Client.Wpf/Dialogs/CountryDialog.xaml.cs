using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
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
    /// Interaction logic for CountryDialog.xaml
    /// </summary>
    public partial class CountryDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.Country? _country;
        private IEnumerable<TextBox>? _textboxes;
        public CountryDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += CountryDialog_ContentRendered;
            Closing += CountryDialog_Closing;
            KeyDown += CountryDialog_KeyDown;
            dgCountries.SizeChanged += DgCountries_SizeChanged;
            App.DialogHelper.FillContinentCombobox(cboContinent, App.DataShare.ContinentCollection);
            App.DialogHelper.FillCountryGrid(dgCountries, App.DataShare.CountryCollection);
            App.EventHelper.ContinentCollectionChanged += EventHelper_ContinentCollectionChanged;
            App.EventHelper.CountryCollectionChanged += EventHelper_CountryCollectionChanged;
            _settings.Load();
        }

        private bool DataValidated()
        {
            bool result = true;
            _country = DataContext as Entity.Country;
            if (_country != null)
            {
                if (string.IsNullOrEmpty(_country.Name) || _country.ContinentId == 0)
                {
                    result = false;
                }
            }
            return result;
        }
        private void DoAdd()
        {
            _country = new();
            DataContext = _country;
            SetGui();
            txtName.Focus();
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
            _country = DataContext as Entity.Country;
            if (_country == null || !DataValidated()) return;
            if (_country.Id == 0)
            {
                _country = App.DataShare.Repositories.CountryRepository.Create(_country);
            }
            else
            {
                _country = App.DataShare.Repositories.CountryRepository.Create(_country);
            }
            DataContext = _country;
            SetGui();
            if (CloseAfter)
            {
                DoClose();
            }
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
            _country = DataContext as Entity.Country;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_country == null) return;
            if (_country.Id == 0)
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
        private void CountryDialog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                DoClose();
            }
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                if (e.Key == Key.N && btnAdd.IsEnabled)
                {
                    e.Handled = true;
                    DoAdd();
                }
                if (e.Key == Key.S)
                {
                    e.Handled = true;
                    DoSave(false);
                }
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                {
                    if (e.Key == Key.S)
                    {
                        e.Handled = true;
                        DoSave(true);
                    }
                }
            }
        }

        private void CountryDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void CountryDialog_ContentRendered(object? sender, EventArgs e)
        {
            SetGui();
            SetEnvironments();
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
        private void DgCountries_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            var width = dgCountries.ActualWidth;
            dgCountries.Columns[1].Width = width - 48 - 48 - 8;
        }

        private void lblContinent_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            App.DialogHelper.ShowContinents(new());
        }
        private void EventHelper_CountryCollectionChanged(object sender, EventArgs e)
        {
            App.DialogHelper.FillCountryGrid(dgCountries, App.DataShare.CountryCollection);
        }

        private void EventHelper_ContinentCollectionChanged(object sender, EventArgs e)
        {
            App.DialogHelper.FillContinentCombobox(cboContinent, App.DataShare.ContinentCollection);
        }

        private void dgCountries_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _country = dgCountries.SelectedItem as Entity.Country;
            DataContext = _country;
            SetGui();
            txtName.Focus();
        }
    }
}
