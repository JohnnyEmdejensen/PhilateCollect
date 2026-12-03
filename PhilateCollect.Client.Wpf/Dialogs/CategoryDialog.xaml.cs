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
    /// Interaction logic for CategoryDialog.xaml
    /// </summary>
    public partial class CategoryDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.Category? _category;
        private IEnumerable<TextBox>? _textboxes;
        public CategoryDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += CategoryDialog_ContentRendered;
            Closing += CategoryDialog_Closing;
            KeyDown += CategoryDialog_KeyDown;
            App.EventHelper.CategoryCollectionChanged += EventHelper_CategoryCollectionChanged;
            FillControls();
            _settings.Load();
        }


        private void DoAdd()
        {
            var category = new Entity.Category();
            DataContext = category;
            SetGui();
            txtKey.Focus();
        }   
        private void DoClose()
        {
            bool allow = true;
            var message = App.Current.Resources["closeoncreatingcategory"].ToString();
            var title = App.Current.Resources["closecategory"].ToString();
            _category = DataContext as Entity.Category;
            if (message != null && title != null && _category != null && _category.Id == 0)
            {
                if (MessageBox.Show(message.Replace("|", Environment.NewLine), title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                {
                    allow = false;
                }
            }
            if (allow)
                Close();
        }
        private void DoDelete()
        {
            var message = App.Current.Resources["wanttodeletecategor"].ToString();
            var title = App.Current.Resources["deletecategory"].ToString();
            if (MessageBox.Show(string.Format(message, _category?.Value), title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (_category != null)
                {
                    App.DataShare.Repositories.CategoryRepository.Delete(_category.Id);
                    _category = null;
                    DataContext = _category;
                    SetGui();
                }
            }
        }
        private void DoSave(bool CloseAfter)
        {
            _category = DataContext as Entity.Category;
            if (_category == null) return;
            if (_category.Id == 0)
            {
                _category = App.DataShare.Repositories.CategoryRepository.Create(_category);
            }
            else
            {
                _category = App.DataShare.Repositories.CategoryRepository.Update(_category);
            }
            DataContext = _category;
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
            App.DialogHelper.FillCategoryGrid(dgCategories, App.DataShare.CategoryCollection);
            Mouse.OverrideCursor = c;
        }

        private void CategoryDialog_KeyDown(object sender, KeyEventArgs e)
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
                if ((e.Key == Key.Delete || e.Key == Key.D) && btnDelete.IsEnabled)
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
            _category = DataContext as Entity.Category;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_category == null) return;
            if (_category.Id == 0)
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

        private void CategoryDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void CategoryDialog_ContentRendered(object? sender, EventArgs e)
        {
            _category = DataContext as Entity.Category;
            SetGui();
            SetEnvironments();
            if (_category != null && _category.Id == 0)
            {
                txtKey.Focus();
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
        private void Ctrl_GotFocus(object sender, RoutedEventArgs e)
        {
            var item = sender as TextBox;
            if (item != null)
            {
                item.SelectAll();
            }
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

        private void dgCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _category = dgCategories.SelectedItem as Entity.Category;
            DataContext = _category;
            SetGui();
            txtKey.Focus();
        }

        private void EventHelper_CategoryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCategoryGrid(dgCategories, App.DataShare.CategoryCollection);
            Mouse.OverrideCursor = c;
        }
    }
}
