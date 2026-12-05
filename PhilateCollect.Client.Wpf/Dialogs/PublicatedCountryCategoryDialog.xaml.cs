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
    /// Interaction logic for PublicatedCountryCategoryDialog.xaml
    /// </summary>
    public partial class PublicatedCountryCategoryDialog : Window
    {
        private Internals.DialogSettings _settings;
        private IEnumerable<TextBox>? _textboxes;
        private Entity.PublicationCountryCategoryLink? _link;
        public PublicatedCountryCategoryDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += PublicatedCountryCategoryDialog_ContentRendered;
            Closing += PublicatedCountryCategoryDialog_Closing;
            KeyDown += PublicatedCountryCategoryDialog_KeyDown;
            App.EventHelper.PublicationCountryCategoryLinkViewCollectionChanged += EventHelper_PublicationCountryCategoryLinkViewCollectionChanged;
            App.EventHelper.CategoryCollectionChanged += EventHelper_CategoryCollectionChanged;
            App.EventHelper.PublicationCountryCollectionChanged += EventHelper_PublicationCountryCollectionChanged;
            FillControls();
            _settings.Load();
        }

        private void DoAdd()
        {
            _link = new Entity.PublicationCountryCategoryLink();
            DataContext = _link;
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
            _link = DataContext as Entity.PublicationCountryCategoryLink;
            if (_link == null) return;
            if (_link.Id == 0)
            {
                _link = App.DataShare.Repositories.PublicationCountryCategoryLinkRepository.Create(_link);
            }
            else
            {
                _link = App.DataShare.Repositories.PublicationCountryCategoryLinkRepository.Update(_link);
            }
            DataContext = _link;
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
            App.DialogHelper.FillPublicationCountryComboBox(cboPublicationCountry, App.DataShare.PublicationCountryCollection);
            App.DialogHelper.FillCategoryComboBox(cboCategory, App.DataShare.CategoryCollection);
            App.DialogHelper.FillPublicationCountryLinkGrid(dgLinks, App.DataShare.PublicationCountryCategoryLinkViewCollection);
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
            _link = DataContext as Entity.PublicationCountryCategoryLink;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_link == null) return;
            if (_link.PublicationCountryId == 0)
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


        private void PublicatedCountryCategoryDialog_KeyDown(object sender, KeyEventArgs e)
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

        private void PublicatedCountryCategoryDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void PublicatedCountryCategoryDialog_ContentRendered(object? sender, EventArgs e)
        {
            _link = DataContext as Entity.PublicationCountryCategoryLink;
            SetEnvironments();
            SetGui();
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

        private void dgLinks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var item = dgLinks.SelectedItem as Models.PublicationCountryCategoryLinkView;
            if (item == null || App.DataShare.PublicationCountryCategoryLinkCollection == null) return;
            _link = App.DataShare.PublicationCountryCategoryLinkCollection.FirstOrDefault(x => x.Id == item.PublicationCountryId);
            DataContext = _link;
            SetGui();
        }
        private void EventHelper_PublicationCountryCategoryLinkViewCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillPublicationCountryLinkGrid(dgLinks, App.DataShare.PublicationCountryCategoryLinkViewCollection);
            Mouse.OverrideCursor = c;
        }
        private void EventHelper_PublicationCountryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillPublicationCountryComboBox(cboPublicationCountry, App.DataShare.PublicationCountryCollection);
            Mouse.OverrideCursor = c;
        }

        private void EventHelper_CategoryCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillCategoryComboBox(cboCategory, App.DataShare.CategoryCollection);
            Mouse.OverrideCursor = c;
        }
    }
}
