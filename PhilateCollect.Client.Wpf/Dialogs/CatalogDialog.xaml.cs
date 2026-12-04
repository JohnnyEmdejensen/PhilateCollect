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
    /// Interaction logic for CatalogDialog.xaml
    /// </summary>
    public partial class CatalogDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.Catalog? _catalog;
        private IEnumerable<TextBox>? _textboxes;
        public CatalogDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += CatalogDialog_ContentRendered;
            Closing += CatalogDialog_Closing;
            KeyDown += CatalogDialog_KeyDown;
            App.EventHelper.CatalogCollectionChanged += EventHelper_CatalogCollectionChanged;
            FillControls();
            _settings.Load();
        }


        private void DoAdd()
        {
            _catalog = new();
            DataContext = _catalog;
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
            _catalog = DataContext as Entity.Catalog;
            if (_catalog == null) return;
            var message = App.Current.Resources["wanttodeletecatalog"].ToString();
            var title = App.Current.Resources["deletecatalog"].ToString();
            if (message != null && title != null)
            {
                if (MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _catalog = App.DataShare.Repositories.CatalogRepository.Delete(_catalog.Id);
                }
            }
        }
        private void DoSave(bool CloseAfter)
        {
            _catalog = DataContext as Entity.Catalog;
            if (_catalog == null) return;
            if (_catalog.Id == 0)
            {
                _catalog = App.DataShare.Repositories.CatalogRepository.Create(_catalog);
            }
            else
            {
                _catalog = App.DataShare.Repositories.CatalogRepository.Update(_catalog);
            }
            DataContext = _catalog;
            SetGui();
            if (CloseAfter)
                DoClose();
        }
        private void SetEnvironments()
        {
            _textboxes = App.ToolsHelper.FindVisualChildren<TextBox>(this);
            foreach (var ctrl in _textboxes)
            {
                ctrl.GotFocus += Ctrl_GotFocus;
            }
        }
        private void FillControls()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCatalogGrid(dgCatalogs, App.DataShare.CatalogCollection);
            Mouse.OverrideCursor = c;
        }
        private void SetGui()
        {
            _catalog = DataContext as Entity.Catalog;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_catalog == null) return;
            if (_catalog.Id == 0)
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

        private void CatalogDialog_KeyDown(object sender, KeyEventArgs e)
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

        private void CatalogDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void CatalogDialog_ContentRendered(object? sender, EventArgs e)
        {
            _catalog = DataContext as Entity.Catalog;
            SetEnvironments();
            SetGui();
            if (_catalog != null && _catalog.Id == 0)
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

        private void dgColors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _catalog  = dgCatalogs.SelectedItem as Entity.Catalog;
            DataContext = _catalog;
            SetGui();
            txtKey.Focus();
        }
        private void Ctrl_GotFocus(object sender, RoutedEventArgs e)
        {
            var item = sender as TextBox;
            if (item != null)
            {
                item.SelectAll();
            }
        }

        private void dgCatalogs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillColorGrid(dgCatalogs, App.DataShare.ColorCollection);
            Mouse.OverrideCursor = c;
        }
        private void EventHelper_CatalogCollectionChanged(object sender, EventArgs e)
        {
            FillControls();
        }
    }
}
