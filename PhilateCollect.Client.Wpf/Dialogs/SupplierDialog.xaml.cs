using PhilateCollect.Entity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Interaction logic for SupplierDialog.xaml
    /// </summary>
    public partial class SupplierDialog : Window
    {
        private Entity.Supplier? _supplier;
        private Internals.DialogSettings _settings;
        private IEnumerable<TextBox>? _textboxes;

        public SupplierDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += SupplierDialog_ContentRendered;
            Closing += SupplierDialog_Closing;
            KeyDown += SupplierDialog_KeyDown;
            App.EventHelper.SupplierViewCollectionChanged += EventHelper_SupplierViewCollectionChanged;
            App.EventHelper.CountryCollectionChanged += EventHelper_CountryCollectionChanged;
            FillControls();
            _settings.Load();
        }

        private void DoAdd()
        {
            _supplier = new();
            DataContext = _supplier;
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
            _supplier = DataContext as Entity.Supplier;
            if (_supplier == null) return;

            if (_supplier.Id ==0)
            {
                _supplier = App.DataShare.Repositories.SupplierRepository.Create(_supplier);
            }
            else
            {
                _supplier = App.DataShare.Repositories.SupplierRepository.Update(_supplier);
            }
            DataContext = _supplier;
            SetGui();
            if (CloseAfter)
                DoClose();
        }
        private void FillControls()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCountryCombobox(cboCountry, App.DataShare.CountryCollection);
            App.DialogHelper.FillSupplierGrid(dgSuppliers, App.DataShare.SupplierViewCollection);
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
            _supplier = DataContext as Entity.Supplier;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_supplier == null) return;
            if (_supplier.Id == 0)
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
        private void SupplierDialog_KeyDown(object sender, KeyEventArgs e)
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

        private void SupplierDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void SupplierDialog_ContentRendered(object? sender, EventArgs e)
        {
            _supplier = DataContext as Entity.Supplier;
            SetEnvironments();
            SetGui();
            txtName.Focus();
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

        private void Ctrl_GotFocus(object sender, RoutedEventArgs e)
        {
            var item = sender as TextBox;
            if (item != null)
            {
                item.SelectAll();
            }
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

        private void dgSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnWeb.IsEnabled = false;
            var item = dgSuppliers.SelectedItem as Models.SupplierView;
            if (item == null || App.DataShare.SupplierCollection == null) return;
            _supplier = App.DataShare.SupplierCollection.FirstOrDefault(x => x.Id == item.Id);
            DataContext = _supplier;
            SetGui();
            txtName.Focus();
            btnWeb.IsEnabled = true;
        }
        private void EventHelper_CountryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCountryCombobox(cboCountry, App.DataShare.CountryCollection);
            Mouse.OverrideCursor = c;
        }
        private void EventHelper_SupplierViewCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillSupplierGrid(dgSuppliers, App.DataShare.SupplierViewCollection);
            Mouse.OverrideCursor = c;
        }

        private void btnWeb_Click(object sender, RoutedEventArgs e)
        {
            _supplier = DataContext as Entity.Supplier;
            if (_supplier == null) return;
            string url = _supplier.Website ?? "";
            if (string.IsNullOrEmpty(url)) return;
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
    }
}
