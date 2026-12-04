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
    /// Interaction logic for ColorDialog.xaml
    /// </summary>
    public partial class ColorDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.Color? _color;
        private IEnumerable<TextBox>? _textboxes;
        public ColorDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += ColorDialog_ContentRendered;
            Closing += ColorDialog_Closing;
            KeyDown += ColorDialog_KeyDown;
            App.EventHelper.ColorCollectionChanged += EventHelper_ColorCollectionChanged;
            FillControls();
            _settings.Load();
        }

        private void DoAdd()
        {
            _color = new();
            DataContext = _color;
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
            _color = DataContext as Entity.Color;
            if (_color == null) return;
            var message = App.Current.Resources["wanttodeletecolor"].ToString();
            var title = App.Current.Resources["deletecolor"].ToString();
            if (message != null && title != null)
            {
                if (MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _color = App.DataShare.Repositories.ColorRepository.Delete(_color.Id);
                }
            }
        }
        private void DoSave(bool CloseAfter)
        {
            _color = DataContext as Entity.Color;
            if (_color == null) return;
            if (_color.Id == 0)
            {
                _color = App.DataShare.Repositories.ColorRepository.Create(_color);
            }
            else
            {
                _color = App.DataShare.Repositories.ColorRepository.Update(_color);
            }
            DataContext = _color;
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
            App.DialogHelper.FillColorGrid(dgColors, App.DataShare.ColorCollection);
            Mouse.OverrideCursor = c;
        }
        private void SetGui()
        {
            _color = DataContext as Entity.Color;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_color == null) return;
            if (_color.Id == 0)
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

        private void ColorDialog_KeyDown(object sender, KeyEventArgs e)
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

        private void ColorDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void ColorDialog_ContentRendered(object? sender, EventArgs e)
        {
            _color = DataContext as Entity.Color;
            SetEnvironments();
            SetGui();
            if (_color != null && _color.Id == 0)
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
            _color = dgColors.SelectedItem as Entity.Color;
            DataContext = _color;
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
        private void EventHelper_ColorCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillColorGrid(dgColors, App.DataShare.ColorCollection);
            Mouse.OverrideCursor = c;
        }
    }
}
