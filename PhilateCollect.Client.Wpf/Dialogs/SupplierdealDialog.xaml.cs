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
    /// Interaction logic for SupplierdealDialog.xaml
    /// </summary>
    public partial class SupplierdealDialog : Window
    {
        private Entity.SupplierDeals? _deal;
        public Internals.DialogSettings _settings;
        private IEnumerable<TextBox>? _textboxes;

        public SupplierdealDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += SupplierdealDialog_ContentRendered;
            Closing += SupplierdealDialog_Closing;
            KeyDown += SupplierdealDialog_KeyDown;
            FillControls();
            App.EventHelper.SupplierCollectionChanged += EventHelper_SupplierCollectionChanged;
            App.EventHelper.SupplierDealViewCollectionChanged += EventHelper_SupplierDealViewCollectionChanged;
            _settings.Load();
        }


        private void DoAdd()
        {
            _deal = new();
            DataContext = _deal;
            SetGui();
            cboSupplier.Focus();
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
            _deal = DataContext as Entity.SupplierDeals;
            if (_deal == null) return;
            _deal.Purchased = App.ToolsHelper.ConvertStringToIssued(_deal.PurchesedFormatted);
            if (_deal.Id == 0)
            {
                _deal = App.DataShare.Repositories.SupplierDealRepository.Create(_deal);
            }
            else
            {
                _deal = App.DataShare.Repositories.SupplierDealRepository.Update(_deal);
            }
            DataContext = _deal;
            SetGui();
            if (CloseAfter)
            {
                DoClose();
            }
        }
        private void FillControls()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillSupplierCombobox(cboSupplier, App.DataShare.SupplierCollection);
            App.DialogHelper.FillSupplierDealGrid(dgSupplierdeals, App.DataShare.SupplierDealViewCollection);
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
            _deal = DataContext as Entity.SupplierDeals;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_deal == null) return;
            if (_deal.Id == 0)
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

        private void SupplierdealDialog_KeyDown(object sender, KeyEventArgs e)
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

        private void SupplierdealDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void SupplierdealDialog_ContentRendered(object? sender, EventArgs e)
        {
            _deal = DataContext as Entity.SupplierDeals;
            SetEnvironments();
            SetGui();
            cboSupplier.Focus();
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

        private void dgSupplierdeals_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var item = dgSupplierdeals.SelectedItem as Models.SupplierdealView;
            if (item == null || App.DataShare.SupplierDealCollection == null) return;
            _deal = App.DataShare.SupplierDealCollection.FirstOrDefault(x => x.Id == item.Id);
            if (_deal == null) return;
            _deal.PurchesedFormatted = App.ToolsHelper.ConvertIssuedToString(_deal.Purchased);
            DataContext = _deal;
            SetGui();
        }
        private void Ctrl_GotFocus(object sender, RoutedEventArgs e)
        {
            var item = sender as TextBox;
            if (item != null)
            {
                item.SelectAll();
            }
        }
        private void EventHelper_SupplierDealViewCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillSupplierDealGrid(dgSupplierdeals, App.DataShare.SupplierDealViewCollection);
            Mouse.OverrideCursor = c;
        }

        private void EventHelper_SupplierCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillSupplierCombobox(cboSupplier, App.DataShare.SupplierCollection);
            Mouse.OverrideCursor = c;
        }
    }
}
