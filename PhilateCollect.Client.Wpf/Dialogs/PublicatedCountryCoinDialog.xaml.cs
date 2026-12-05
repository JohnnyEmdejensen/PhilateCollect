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
    /// Interaction logic for PublicatedCountryCoinDialog.xaml
    /// </summary>
    public partial class PublicatedCountryCoinDialog : Window
    {
        private Internals.DialogSettings _settings;
        private Entity.PublicationCountryCoinLink? _link;
        public PublicatedCountryCoinDialog()
        {
            InitializeComponent();
            _settings = new(this);
            ContentRendered += PublicatedCountryCoinDialog_ContentRendered;
            Closing += PublicatedCountryCoinDialog_Closing;
            KeyDown += PublicatedCountryCoinDialog_KeyDown;
            App.EventHelper.PublicationCountryCoinLinkViewCollectionChanged += EventHelper_PublicationCountryCoinLinkViewCollectionChanged;
            FillControls();
            _settings.Load();
        }


        private void DoAdd()
        {
            _link = new();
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
            _link = DataContext as Entity.PublicationCountryCoinLink;
            if (_link == null) return;
            if (_link.Id == 0)
            {
                _link = App.DataShare.Repositories.PublicationCountryCoinLinkRepository.Create(_link);   
            }
            else
            {
                _link = App.DataShare.Repositories.PublicationCountryCoinLinkRepository.Update(_link);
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
            App.DialogHelper.FillPublicationCountryCombobox(cboPublicationCountry, App.DataShare.PublicationCountryCollection);
            App.DialogHelper.FillPublicationCountryCoinLinkGrid(dgPublicationCountryCoinLinks, App.DataShare.PublicationCountryCoinLinkViewCollection);
            App.DialogHelper.FillCoinCombobox(cboCoin, App.DataShare.CoinCollection);
            Mouse.OverrideCursor = c;
        }
        private void SetGui()
        {
            _link = DataContext as Entity.PublicationCountryCoinLink;
            btnAdd.IsEnabled = true;
            btnSave.IsEnabled = false;
            btnSaveClose.IsEnabled = false;
            btnDelete.IsEnabled = false;
            if (_link == null) return;
            if (_link.Id == 0)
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
        private void PublicatedCountryCoinDialog_KeyDown(object sender, KeyEventArgs e)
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

        private void PublicatedCountryCoinDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _settings.Save();
        }

        private void PublicatedCountryCoinDialog_ContentRendered(object? sender, EventArgs e)
        {
            _link = DataContext as Entity.PublicationCountryCoinLink;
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
        private void EventHelper_PublicationCountryCoinLinkViewCollectionChanged(object sender, EventArgs e)
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            App.DialogHelper.FillPublicationCountryCoinLinkGrid(dgPublicationCountryCoinLinks, App.DataShare.PublicationCountryCoinLinkViewCollection);
            Mouse.OverrideCursor = c;
        }

        private void dgPublicationCountryCoinLinks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _link = dgPublicationCountryCoinLinks.SelectedItem as Entity.PublicationCountryCoinLink;
            DataContext = _link;
            SetGui();            
        }
    }
}
