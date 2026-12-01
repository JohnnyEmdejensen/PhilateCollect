using PhilateCollect.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    /// Interaction logic for ContinentDialog.xaml
    /// </summary>
    public partial class ContinentDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.Continent? _continent;
        private IEnumerable<TextBox>? _textboxes;
        public ContinentDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += ContinentDialog_ContentRendered;
            Closing += ContinentDialog_Closing;
            KeyDown += ContinentDialog_KeyDown;
            App.DialogHelper.FillContinentsGrid(dgContinents, App.DataShare.ContinentCollection);
            _settings.Load();
        }

        private bool DataValidated()
        {
            bool result = true;
            _continent = DataContext as Entity.Continent;
            if (_continent != null)
            {
                if (string.IsNullOrEmpty(_continent.Key) || string.IsNullOrEmpty(_continent.Value) || string.IsNullOrEmpty(_continent.UKValue))
                {
                    result = false;
                }
            }
            return result;
        }
        private void DoAdd()
        {
            _continent = new();
            DataContext = _continent;
            SetGui();
            ImageSource src = new BitmapImage(new Uri("/Images/add_24.png", UriKind.Relative));
            imgDialogState.Source = src;
            imgDialogState.Visibility = Visibility.Visible;
        }

        private void DoClose()
        {
            bool allow = true;
            _continent = DataContext as Entity.Continent;
            if (_continent != null)
            {
                if (_continent.Id == 0)
                {
                    // ask if closing on a new continent creation.
                    var message = App.Current.Resources["closeoncreatingcontinent"].ToString();
                    var title = App.Current.Resources["closecontinent"].ToString();
                    if (message != null && title != null)
                    {
                        if (MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                        {
                            allow = false;
                        }
                    }
                }
            }
            if (allow)
                Close();
        }
        private void DoDelete()
        {
            _continent = DataContext as Entity.Continent;
            if (_continent == null) return;
            var message = App.Current.Resources["wanttodeletecontinent"].ToString();
            var title = App.Current.Resources["deletecontinent"].ToString();
            if (message != null && title != null)
            {
                if (MessageBox.Show(message.Replace("|", Environment.NewLine), title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _continent = App.DataShare.Repositories.ContinentRepository.Delete(_continent.Id);
                }
                _continent = null;
                DataContext = _continent;
                SetGui();
            }
        }

        private void DoSave(bool CloseAfter)
        {
            _continent = DataContext as Entity.Continent;
            if (_continent == null || !DataValidated()) return;
            imgDialogState.Visibility = Visibility.Collapsed;

            if (_continent.Id == 0)
            {
                _continent = App.DataShare.Repositories.ContinentRepository.Create(_continent);
            }
            else
            {
                _continent = App.DataShare.Repositories.ContinentRepository.Update(_continent);
            }
            DataContext = _continent;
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
        private void SetGui()
        {
            _continent = DataContext as Entity.Continent;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_continent == null) return;
            if (_continent.Id == 0)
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
        private void ContinentDialog_KeyDown(object sender, KeyEventArgs e)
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
                    btnAdd.Focus();
                    DoAdd();
                }
                if (e.Key == Key.S && btnSave.IsEnabled)
                {
                    e.Handled = true;
                    btnSave.Focus();
                    DoSave(false);
                }
                if ((e.Key == Key.D || e.Key == Key.Delete) && btnDelete.IsEnabled)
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

        private void ContinentDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void ContinentDialog_ContentRendered(object? sender, EventArgs e)
        {
            _continent = DataContext as Entity.Continent;
            SetGui();
            SetEnvironments();
            if (_continent != null && _continent.Id == 0)
                txtKey.Focus();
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

        private void dgContinents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _continent = dgContinents.SelectedItem as Entity.Continent;
            DataContext = _continent;
            SetGui();
            txtKey.Focus();
        }
    }
}
