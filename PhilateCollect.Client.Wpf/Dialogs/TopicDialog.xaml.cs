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
    /// Interaction logic for TopicDialog.xaml
    /// </summary>
    public partial class TopicDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.Topic? _topic;
        private IEnumerable<TextBox>? _textboxes;

        public TopicDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += TopicDialog_ContentRendered;
            Closing += TopicDialog_Closing;
            KeyDown += TopicDialog_KeyDown;
            App.EventHelper.TopicCollectionChanged += EventHelper_TopicCollectionChanged;
            FillCOntrols();
            _settings.Load();
        }


        private void DoAdd()
        {
            _topic = new();
            DataContext = _topic;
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
            _topic = DataContext as Entity.Topic;
        }
        private void DoSave(bool CloseAfter)
        {
            _topic = DataContext as Entity.Topic;
            if (_topic == null) return;
            if (_topic.Id == 0)
            {
                _topic = App.DataShare.Repositories.TopicRepository.Create(_topic);
            }
            else
            {
                _topic = App.DataShare.Repositories.TopicRepository.Update(_topic);
            }
            DataContext = _topic;
            SetGui();
            if (CloseAfter)
            {
                DoClose();
            }
        }
        private void FillCOntrols()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillTopicGrid(dgTopics, App.DataShare.TopicCollection);
            Mouse.OverrideCursor = c;
        }
        private void SetGui()
        {
            _topic = DataContext as Entity.Topic;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_topic == null) return;
            if (_topic.Id == 0)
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
        private void TopicDialog_KeyDown(object sender, KeyEventArgs e)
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

        private void TopicDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void TopicDialog_ContentRendered(object? sender, EventArgs e)
        {
            _topic = DataContext as Entity.Topic;
            SetGui();
            SetEnvironments();
            if (_topic != null && _topic.Id == 0)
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

        private void dgTopics_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private void SetEnvironments()
        {
            _textboxes = App.ToolsHelper.FindVisualChildren<TextBox>(this);
            foreach (var ctrl in _textboxes)
            {
                ctrl.GotFocus += Ctrl_GotFocus;
            }
        }
        private void Ctrl_GotFocus(object sender, RoutedEventArgs e)
        {
            var item = sender as TextBox;
            if (item != null)
            {
                item.SelectAll();
            }
        }
        private void EventHelper_TopicCollectionChanged(object sender, EventArgs e)
        {
            FillCOntrols();
        }
    }
}
